package com.techservice.android.ui.ordenes

import androidx.lifecycle.ViewModel
import androidx.lifecycle.viewModelScope
import com.techservice.android.data.model.OrdenDto
import com.techservice.android.data.remote.RetrofitClient
import com.techservice.android.data.session.SessionManager
import kotlinx.coroutines.flow.MutableStateFlow
import kotlinx.coroutines.flow.StateFlow
import kotlinx.coroutines.flow.asStateFlow
import kotlinx.coroutines.flow.update
import kotlinx.coroutines.launch
import retrofit2.Response

data class OrdenesUiState(
    val todasLasOrdenes: List<OrdenDto> = emptyList(),
    val ordenesFiltradas: List<OrdenDto> = emptyList(),
    val busqueda: String = "",
    val estadoSeleccionado: String = "Todas",
    val cargando: Boolean = false,
    val error: String? = null,
    val nombreUsuario: String = SessionManager.usuarioActual?.nombreCompleto ?: "Técnico",
    val esAdmin: Boolean = SessionManager.usuarioActual?.tecnicoId == null
)

class OrdenesViewModel(
    private val obtenerOrdenes: suspend () -> Response<List<OrdenDto>>,
    cargarAlIniciar: Boolean = true
) : ViewModel() {

    constructor() : this(
        obtenerOrdenes = { RetrofitClient.api.getOrdenes() },
        cargarAlIniciar = true
    )

    private val _uiState = MutableStateFlow(OrdenesUiState())
    val uiState: StateFlow<OrdenesUiState> = _uiState.asStateFlow()

    init {
        if (cargarAlIniciar) {
            cargarOrdenes()
        }
    }

    fun cargarOrdenes() {
        viewModelScope.launch {
            _uiState.update { it.copy(cargando = true, error = null) }
            try {
                val response = obtenerOrdenes()
                if (response.isSuccessful) {
                    val listaCompleta = response.body().orEmpty()
                    val tecnicoId = SessionManager.usuarioActual?.tecnicoId

                    // Si el usuario tiene tecnicoId, solo ve sus órdenes asignadas.
                    // Si es Admin (tecnicoId == null), ve todas las órdenes.
                    val ordenesDelUsuario = if (tecnicoId != null) {
                        listaCompleta.filter { it.tecnicoId == tecnicoId }
                    } else {
                        listaCompleta
                    }.sortedByDescending { it.ordenId }

                    _uiState.update { state ->
                        state.copy(
                            todasLasOrdenes = ordenesDelUsuario,
                            ordenesFiltradas = filtrar(
                                ordenesDelUsuario,
                                state.busqueda,
                                state.estadoSeleccionado
                            ),
                            cargando = false
                        )
                    }
                } else {
                    _uiState.update {
                        it.copy(
                            cargando = false,
                            error = "No se pudieron cargar las órdenes (${response.code()})."
                        )
                    }
                }
            } catch (e: Exception) {
                _uiState.update {
                    it.copy(
                        cargando = false,
                        error = "Error de conexión al consultar las órdenes."
                    )
                }
            }
        }
    }

    fun onBusquedaChange(texto: String) {
        _uiState.update { state ->
            state.copy(
                busqueda = texto,
                ordenesFiltradas = filtrar(
                    state.todasLasOrdenes,
                    texto,
                    state.estadoSeleccionado
                )
            )
        }
    }

    fun onEstadoChange(estado: String) {
        _uiState.update { state ->
            state.copy(
                estadoSeleccionado = estado,
                ordenesFiltradas = filtrar(
                    state.todasLasOrdenes,
                    state.busqueda,
                    estado
                )
            )
        }
    }

    fun cerrarSesion() {
        SessionManager.cerrarSesion()
    }

    private fun filtrar(
        lista: List<OrdenDto>,
        busqueda: String,
        estado: String
    ): List<OrdenDto> {
        val query = busqueda.trim().lowercase()
        return lista.filter { orden ->
            val coincideEstado = estado == "Todas" ||
                    orden.estadoNombre.equals(estado, ignoreCase = true)

            val coincideTexto = query.isEmpty() ||
                    orden.codigoTracking.lowercase().contains(query) ||
                    orden.marcaModelo.lowercase().contains(query) ||
                    (orden.clienteNombre?.lowercase()?.contains(query) == true) ||
                    orden.falloReportado.lowercase().contains(query)

            coincideEstado && coincideTexto
        }
    }
}