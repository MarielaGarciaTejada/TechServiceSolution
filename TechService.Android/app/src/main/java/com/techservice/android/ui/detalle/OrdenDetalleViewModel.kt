package com.techservice.android.ui.detalle

import androidx.lifecycle.ViewModel
import androidx.lifecycle.viewModelScope
import com.techservice.android.data.model.OrdenDto
import com.techservice.android.data.model.OrdenRepuestoDto
import com.techservice.android.data.remote.RetrofitClient
import kotlinx.coroutines.flow.MutableStateFlow
import kotlinx.coroutines.flow.StateFlow
import kotlinx.coroutines.flow.asStateFlow
import kotlinx.coroutines.flow.update
import kotlinx.coroutines.launch
import retrofit2.Response

data class EstadoOrdenOption(
    val id: Int,
    val valorApi: String,
    val etiqueta: String
)

val ESTADOS_ORDEN_VALIDOS = listOf(
    EstadoOrdenOption(1, "Recibido", "Recibido en Taller"),
    EstadoOrdenOption(2, "RevisionPlaca", "Revisión de Placa / Diagnóstico"),
    EstadoOrdenOption(3, "EsperandoAprobacion", "Esperando Aprobación del Cliente"),
    EstadoOrdenOption(4, "CambioPieza", "Cambio de Pieza / En Reparación"),
    EstadoOrdenOption(5, "PruebasEncendido", "Pruebas de Encendido y Calidad"),
    EstadoOrdenOption(6, "Reparado", "Reparado (Listo para Entrega)"),
    EstadoOrdenOption(7, "Entregado", "Entregado al Cliente")
)

fun etiquetaAmigableEstado(valorApi: String): String =
    ESTADOS_ORDEN_VALIDOS.firstOrNull { it.valorApi.equals(valorApi, ignoreCase = true) }?.etiqueta
        ?: valorApi.ifBlank { "Recibido en Taller" }

data class OrdenDetalleUiState(
    val orden: OrdenDto? = null,
    val repuestos: List<OrdenRepuestoDto> = emptyList(),
    val estadoSeleccionado: String = "",
    val cargando: Boolean = false,
    val guardandoEstado: Boolean = false,
    val error: String? = null,
    val mensajeExito: String? = null
)

/**
 * ViewModel encargado de cargar el detalle de una orden, sus repuestos opcionales
 * y actualizar su estado en el backend.
 */
class OrdenDetalleViewModel(
    private val obtenerOrdenPorId: suspend (Int) -> Response<OrdenDto>,
    private val obtenerRepuestosPorOrden: suspend (Int) -> Response<List<OrdenRepuestoDto>>,
    private val enviarActualizacionEstado: suspend (Int, String) -> Response<Unit>
) : ViewModel() {

    constructor() : this(
        obtenerOrdenPorId = { id -> RetrofitClient.api.getOrdenById(id) },
        obtenerRepuestosPorOrden = { id -> RetrofitClient.api.getRepuestosPorOrden(id) },
        enviarActualizacionEstado = { id, nuevoEstado ->
            RetrofitClient.api.actualizarEstadoOrden(id, nuevoEstado)
        }
    )

    private val _uiState = MutableStateFlow(OrdenDetalleUiState())
    val uiState: StateFlow<OrdenDetalleUiState> = _uiState.asStateFlow()

    fun cargarOrden(ordenId: Int) {
        viewModelScope.launch {
            _uiState.update { it.copy(cargando = true, error = null) }
            try {
                val response = obtenerOrdenPorId(ordenId)
                val orden = response.body()
                if (response.isSuccessful && orden != null) {
                    val repuestos = cargarRepuestosSeguros(ordenId)
                    _uiState.update {
                        it.copy(
                            orden = orden,
                            repuestos = repuestos,
                            estadoSeleccionado = orden.estadoNombre,
                            cargando = false,
                            error = null
                        )
                    }
                } else {
                    _uiState.update {
                        it.copy(
                            cargando = false,
                            error = "No se pudo cargar la orden (${response.code()})."
                        )
                    }
                }
            } catch (e: Exception) {
                _uiState.update {
                    it.copy(
                        cargando = false,
                        error = "Error de conexión al consultar la orden."
                    )
                }
            }
        }
    }

    fun onEstadoSeleccionadoChange(nuevoEstado: String) {
        _uiState.update {
            it.copy(
                estadoSeleccionado = nuevoEstado,
                error = null,
                mensajeExito = null
            )
        }
    }

    fun actualizarEstado(ordenId: Int, nuevoEstado: String) {
        if (nuevoEstado.isBlank()) return
        viewModelScope.launch {
            _uiState.update {
                it.copy(guardandoEstado = true, error = null, mensajeExito = null)
            }
            try {
                val response = enviarActualizacionEstado(ordenId, nuevoEstado)
                if (response.isSuccessful) {
                    val recarga = runCatching { obtenerOrdenPorId(ordenId) }.getOrNull()
                    val ordenActualizada = recarga?.takeIf { it.isSuccessful }?.body()
                    val repuestos = if (ordenActualizada != null) {
                        cargarRepuestosSeguros(ordenId)
                    } else {
                        _uiState.value.repuestos
                    }

                    _uiState.update { state ->
                        val ordenFinal = ordenActualizada ?: state.orden?.copy(estadoNombre = nuevoEstado)
                        state.copy(
                            orden = ordenFinal,
                            repuestos = repuestos,
                            estadoSeleccionado = ordenActualizada?.estadoNombre ?: nuevoEstado,
                            guardandoEstado = false,
                            mensajeExito = "Estado actualizado a ${etiquetaAmigableEstado(nuevoEstado)}."
                        )
                    }
                } else {
                    _uiState.update {
                        it.copy(
                            guardandoEstado = false,
                            error = "No se pudo actualizar el estado (${response.code()})."
                        )
                    }
                }
            } catch (e: Exception) {
                _uiState.update {
                    it.copy(
                        guardandoEstado = false,
                        error = "Error de conexión al actualizar el estado."
                    )
                }
            }
        }
    }

    fun limpiarMensajes() {
        _uiState.update { it.copy(error = null, mensajeExito = null) }
    }

    private suspend fun cargarRepuestosSeguros(ordenId: Int): List<OrdenRepuestoDto> =
        try {
            val resp = obtenerRepuestosPorOrden(ordenId)
            if (resp.isSuccessful) resp.body().orEmpty() else emptyList()
        } catch (_: Exception) {
            emptyList()
        }
}
