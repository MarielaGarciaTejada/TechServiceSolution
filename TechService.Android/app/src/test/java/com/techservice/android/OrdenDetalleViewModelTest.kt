package com.techservice.android

import com.techservice.android.data.model.OrdenDto
import com.techservice.android.data.model.OrdenRepuestoDto
import com.techservice.android.ui.detalle.ESTADOS_ORDEN_VALIDOS
import com.techservice.android.ui.detalle.OrdenDetalleViewModel
import kotlinx.coroutines.Dispatchers
import kotlinx.coroutines.ExperimentalCoroutinesApi
import kotlinx.coroutines.test.UnconfinedTestDispatcher
import kotlinx.coroutines.test.resetMain
import kotlinx.coroutines.test.runTest
import kotlinx.coroutines.test.setMain
import okhttp3.MediaType.Companion.toMediaType
import okhttp3.ResponseBody.Companion.toResponseBody
import org.junit.After
import org.junit.Assert.assertEquals
import org.junit.Assert.assertFalse
import org.junit.Assert.assertNotNull
import org.junit.Assert.assertNull
import org.junit.Assert.assertTrue
import org.junit.Before
import org.junit.Test
import retrofit2.Response
import java.io.IOException

@OptIn(ExperimentalCoroutinesApi::class)
class OrdenDetalleViewModelTest {

    private val testDispatcher = UnconfinedTestDispatcher()

    private val ordenEjemplo = OrdenDto(
        ordenId = 10,
        codigoTracking = "TS-2026-0010",
        clienteId = 2,
        clienteNombre = "Maria Lopez",
        clienteTelefono = "809-555-0101",
        tecnicoId = 1,
        tipoEquipoId = 1,
        tipoEquipoNombre = "Celular",
        estadoId = 1,
        estadoNombre = "Recibido",
        prioridadId = 2,
        prioridadNombre = "Express24h",
        marcaModelo = "iPhone 14 Pro",
        numeroSerieImei = "356938035643809",
        pinDesbloqueo = "1234",
        ingresoEnciende = true,
        ingresoPantallaRota = true,
        ingresoMojado = false,
        ingresoDejaCargador = false,
        falloReportado = "Pantalla quebrada"
    )

    private val repuestosEjemplo = listOf(
        OrdenRepuestoDto(
            ordenRepuestoId = 1,
            ordenId = 10,
            itemId = 5,
            cantidad = 1,
            estadoAprobacionId = 1,
            estadoAprobacionNombre = "Aprobado",
            precioUnitario = 4500.0,
            nombreItem = "Pantalla OLED iPhone 14 Pro"
        )
    )

    @Before
    fun setUp() {
        Dispatchers.setMain(testDispatcher)
    }

    @After
    fun tearDown() {
        Dispatchers.resetMain()
    }

    @Test
    fun cargarOrden_exitoso_cargaDatosRepuestosYEstadoSeleccionado() = runTest {
        val vm = OrdenDetalleViewModel(
            obtenerOrdenPorId = { Response.success(ordenEjemplo) },
            obtenerRepuestosPorOrden = { Response.success(repuestosEjemplo) },
            enviarActualizacionEstado = { _, _ -> Response.success(Unit) }
        )

        vm.cargarOrden(10)

        val state = vm.uiState.value
        assertFalse(state.cargando)
        assertNull(state.error)
        assertEquals(ordenEjemplo, state.orden)
        assertEquals(1, state.repuestos.size)
        assertEquals("Recibido", state.estadoSeleccionado)
    }

    @Test
    fun cargarOrden_siFallaRepuestos_mantieneOrdenCargada() = runTest {
        val vm = OrdenDetalleViewModel(
            obtenerOrdenPorId = { Response.success(ordenEjemplo) },
            obtenerRepuestosPorOrden = { throw IOException("Timeout repuestos") },
            enviarActualizacionEstado = { _, _ -> Response.success(Unit) }
        )

        vm.cargarOrden(10)

        val state = vm.uiState.value
        assertFalse(state.cargando)
        assertNull(state.error)
        assertEquals(ordenEjemplo, state.orden)
        assertTrue(state.repuestos.isEmpty())
    }

    @Test
    fun cargarOrden_errorServidor_muestraError() = runTest {
        val errorBody = "Not Found".toResponseBody("text/plain".toMediaType())
        val vm = OrdenDetalleViewModel(
            obtenerOrdenPorId = { Response.error(404, errorBody) },
            obtenerRepuestosPorOrden = { Response.success(emptyList()) },
            enviarActualizacionEstado = { _, _ -> Response.success(Unit) }
        )

        vm.cargarOrden(999)

        assertFalse(vm.uiState.value.cargando)
        assertNull(vm.uiState.value.orden)
        assertEquals("No se pudo cargar la orden (404).", vm.uiState.value.error)
    }

    @Test
    fun actualizarEstado_respuesta204_recargaOrdenYMuestraMensajeExito() = runTest {
        var llamadasGet = 0
        var estadoEnviado: String? = null
        val ordenActualizada = ordenEjemplo.copy(estadoId = 4, estadoNombre = "CambioPieza")

        val vm = OrdenDetalleViewModel(
            obtenerOrdenPorId = {
                llamadasGet++
                if (llamadasGet == 1) Response.success(ordenEjemplo) else Response.success(ordenActualizada)
            },
            obtenerRepuestosPorOrden = { Response.success(emptyList()) },
            enviarActualizacionEstado = { _, nuevoEstado ->
                estadoEnviado = nuevoEstado
                Response.success(204, Unit)
            }
        )

        vm.cargarOrden(10)
        vm.onEstadoSeleccionadoChange("CambioPieza")
        vm.actualizarEstado(10, "CambioPieza")

        val state = vm.uiState.value
        assertEquals("CambioPieza", estadoEnviado)
        assertEquals(2, llamadasGet)
        assertEquals("CambioPieza", state.orden?.estadoNombre)
        assertEquals("CambioPieza", state.estadoSeleccionado)
        assertFalse(state.guardandoEstado)
        assertNull(state.error)
        assertNotNull(state.mensajeExito)
    }

    @Test
    fun estadosOrdenValidos_contieneLos7EstadosExactosDeLaBaseDeDatos() {
        assertEquals(
            listOf(
                "Recibido",
                "RevisionPlaca",
                "EsperandoAprobacion",
                "CambioPieza",
                "PruebasEncendido",
                "Reparado",
                "Entregado"
            ),
            ESTADOS_ORDEN_VALIDOS.map { it.valorApi }
        )
    }
}
