package com.techservice.android.ui.chat

import androidx.lifecycle.ViewModel
import androidx.lifecycle.viewModelScope
import com.techservice.android.data.model.HistorialEventoDto
import com.techservice.android.data.model.MensajeChatDto
import com.techservice.android.data.remote.RetrofitClient
import com.techservice.android.data.session.SessionManager
import kotlinx.coroutines.CoroutineDispatcher
import kotlinx.coroutines.CoroutineScope
import kotlinx.coroutines.Dispatchers
import kotlinx.coroutines.SupervisorJob
import kotlinx.coroutines.flow.MutableStateFlow
import kotlinx.coroutines.flow.StateFlow
import kotlinx.coroutines.flow.asStateFlow
import kotlinx.coroutines.flow.update
import kotlinx.coroutines.launch
import retrofit2.Response

data class OrdenChatUiState(
    val mensajes: List<MensajeChatDto> = emptyList(),
    val conectado: Boolean = false,
    val cargandoHistorial: Boolean = false,
    val enviando: Boolean = false,
    val error: String? = null
)

/**
 * ViewModel encargado de cargar el historial de eventos de la orden,
 * mantener la suscripción SignalR en tiempo real y enviar mensajes.
 */
class OrdenChatViewModel(
    private val obtenerHistorial: suspend (Int) -> Response<List<HistorialEventoDto>>,
    private val crearEventoHistorial: suspend (HistorialEventoDto) -> Response<HistorialEventoDto>,
    private val signalRManager: ChatHubClient,
    private val obtenerAutor: () -> String = {
        SessionManager.usuarioActual?.nombreCompleto ?: "Técnico"
    },
    private val cleanupDispatcher: CoroutineDispatcher = Dispatchers.IO
) : ViewModel() {

    constructor() : this(
        obtenerHistorial = { ordenId -> RetrofitClient.api.getHistorialOrden(ordenId) },
        crearEventoHistorial = { evento -> RetrofitClient.api.crearEventoHistorial(evento) },
        signalRManager = SignalRChatManager()
    )

    private val _uiState = MutableStateFlow(OrdenChatUiState())
    val uiState: StateFlow<OrdenChatUiState> = _uiState.asStateFlow()

    private var trackingActivo: String? = null

    fun iniciarChat(ordenId: Int, codigoTracking: String) {
        if (trackingActivo != null && trackingActivo.equals(codigoTracking, ignoreCase = true)) {
            return
        }
        trackingActivo = codigoTracking

        viewModelScope.launch {
            _uiState.update { it.copy(cargandoHistorial = true, error = null) }

            try {
                val response = obtenerHistorial(ordenId)
                if (response.isSuccessful) {
                    val historial = response.body().orEmpty().map { evento ->
                        MensajeChatDto(
                            codigoTracking = codigoTracking,
                            autor = evento.autor,
                            mensaje = evento.mensaje,
                            origen = evento.origen,
                            fechaHora = evento.fechaHora.orEmpty()
                        )
                    }
                    _uiState.update { it.copy(mensajes = historial, cargandoHistorial = false) }
                } else {
                    _uiState.update {
                        it.copy(
                            cargandoHistorial = false,
                            error = "No se pudo cargar el historial (${response.code()})."
                        )
                    }
                }
            } catch (_: Exception) {
                _uiState.update {
                    it.copy(
                        cargandoHistorial = false,
                        error = "Error de conexión al cargar el historial."
                    )
                }
            }

            signalRManager.conectarYUnirse(
                codigoTracking = codigoTracking,
                onMensajeRecibido = { msg ->
                    if (msg.codigoTracking.equals(codigoTracking, ignoreCase = true)) {
                        _uiState.update { state ->
                            state.copy(mensajes = state.mensajes + msg)
                        }
                    }
                },
                onEstadoConexion = { conectado ->
                    _uiState.update { it.copy(conectado = conectado) }
                }
            )
        }
    }

    fun enviarMensaje(ordenId: Int, codigoTracking: String, texto: String) {
        val textoLimpio = texto.trim()
        if (textoLimpio.isEmpty()) return

        val autor = obtenerAutor()

        viewModelScope.launch {
            _uiState.update { it.copy(enviando = true, error = null) }
            try {
                // Paso A (SQL Server): persistir evento en el API REST
                val evento = HistorialEventoDto(
                    ordenId = ordenId,
                    origen = "Tecnico",
                    autor = autor,
                    mensaje = textoLimpio
                )
                val response = crearEventoHistorial(evento)

                if (response.isSuccessful) {
                    val estabaConectado = _uiState.value.conectado
                    // Paso B (Tiempo real a Blazor): emitir por SignalR
                    signalRManager.enviarMensajeEnVivo(
                        codigoTracking = codigoTracking,
                        autor = autor,
                        mensaje = textoLimpio,
                        origen = "Tecnico"
                    )

                    // Si SignalR está conectado, el mensaje regresa por RecibirMensajeOrden (evita duplicados).
                    // Solo si SignalR no está conectado se muestra localmente el mensaje persistido.
                    if (!estabaConectado) {
                        val guardado = response.body()
                        _uiState.update { state ->
                            state.copy(
                                mensajes = state.mensajes + MensajeChatDto(
                                    codigoTracking = codigoTracking,
                                    autor = autor,
                                    mensaje = textoLimpio,
                                    origen = "Tecnico",
                                    fechaHora = guardado?.fechaHora.orEmpty()
                                )
                            )
                        }
                    }

                    _uiState.update { it.copy(enviando = false) }
                } else {
                    _uiState.update {
                        it.copy(
                            enviando = false,
                            error = "No se pudo enviar el mensaje (${response.code()})."
                        )
                    }
                }
            } catch (_: Exception) {
                _uiState.update {
                    it.copy(
                        enviando = false,
                        error = "Error de conexión al enviar el mensaje."
                    )
                }
            }
        }
    }

    fun desconectar(codigoTracking: String) {
        val tracking = trackingActivo ?: codigoTracking
        trackingActivo = null
        _uiState.update { it.copy(conectado = false) }
        CoroutineScope(SupervisorJob() + cleanupDispatcher).launch {
            signalRManager.desconectar(tracking)
        }
    }

    override fun onCleared() {
        val tracking = trackingActivo
        if (tracking != null) {
            desconectar(tracking)
        }
        super.onCleared()
    }
}
