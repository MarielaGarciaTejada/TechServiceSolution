package com.techservice.android

import com.techservice.android.data.model.OrdenDto
import com.techservice.android.data.model.UsuarioDto
import com.techservice.android.data.session.SessionManager
import com.techservice.android.ui.ordenes.OrdenesViewModel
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
import org.junit.Assert.assertNull
import org.junit.Assert.assertTrue
import org.junit.Before
import org.junit.Test
import retrofit2.Response
import java.io.IOException

@OptIn(ExperimentalCoroutinesApi::class)
class OrdenesViewModelTest {

    private val testDispatcher = UnconfinedTestDispatcher()

    private val ordenesDePrueba = listOf(
        OrdenDto(
            ordenId = 1,
            codigoTracking = "TS-2026-0001",
            clienteId = 1,
            clienteNombre = "Maria Lopez",
            tecnicoId = 1,
            tipoEquipoId = 1,
            tipoEquipoNombre = "Celular",
            estadoId = 1,
            estadoNombre = "Recibido",
            prioridadId = 1,
            prioridadNombre = "Normal",
            marcaModelo = "iPhone 13",
            falloReportado = "Pantalla quebrada"
        ),
        OrdenDto(
            ordenId = 3,
            codigoTracking = "TS-2026-0003",
            clienteId = 2,
            clienteNombre = "Pedro Garcia",
            tecnicoId = 1,
            tipoEquipoId = 1,
            tipoEquipoNombre = "Celular",
            estadoId = 2,
            estadoNombre = "RevisionPlaca",
            prioridadId = 2,
            prioridadNombre = "Express24h",
            marcaModelo = "Samsung S23",
            falloReportado = "No carga bateria"
        ),
        OrdenDto(
            ordenId = 2,
            codigoTracking = "TS-2026-0002",
            clienteId = 3,
            clienteNombre = "Ana Fernandez",
            tecnicoId = 2,
            tipoEquipoId = 2,
            tipoEquipoNombre = "Laptop",
            estadoId = 6,
            estadoNombre = "Reparado",
            prioridadId = 1,
            prioridadNombre = "Normal",
            marcaModelo = "Lenovo ThinkPad",
            falloReportado = "Teclado defectuoso"
        )
    )

    @Before
    fun setUp() {
        Dispatchers.setMain(testDispatcher)
        SessionManager.cerrarSesion()
    }

    @After
    fun tearDown() {
        SessionManager.cerrarSesion()
        Dispatchers.resetMain()
    }

    @Test
    fun cargarOrdenes_comoTecnico_filtraPorTecnicoYOrdenaDescendente() = runTest {
        SessionManager.usuarioActual = UsuarioDto(
            usuarioId = 3,
            nombreUsuario = "tecnico1",
            nombreCompleto = "Carlos Mendoza",
            rolId = 3,
            rolNombre = "Tecnico",
            tecnicoId = 1
        )

        val vm = OrdenesViewModel(obtenerOrdenes = { Response.success(ordenesDePrueba) })

        val state = vm.uiState.value
        assertFalse(state.cargando)
        assertFalse(state.esAdmin)
        assertNull(state.error)
        assertEquals(2, state.todasLasOrdenes.size)
        assertEquals(listOf(3, 1), state.ordenesFiltradas.map { it.ordenId })
    }

    @Test
    fun cargarOrdenes_comoAdmin_muestraTodasLasOrdenes() = runTest {
        SessionManager.usuarioActual = UsuarioDto(
            usuarioId = 1,
            nombreUsuario = "admin",
            nombreCompleto = "Mariela García",
            rolId = 1,
            rolNombre = "Admin",
            tecnicoId = null
        )

        val vm = OrdenesViewModel(obtenerOrdenes = { Response.success(ordenesDePrueba) })

        val state = vm.uiState.value
        assertTrue(state.esAdmin)
        assertEquals(3, state.todasLasOrdenes.size)
        assertEquals(listOf(3, 2, 1), state.ordenesFiltradas.map { it.ordenId })
    }

    @Test
    fun onEstadoChange_filtraPorEstadoYRestauraConTodas() = runTest {
        SessionManager.usuarioActual = UsuarioDto(
            usuarioId = 1,
            nombreUsuario = "admin",
            nombreCompleto = "Mariela García",
            rolId = 1,
            rolNombre = "Admin",
            tecnicoId = null
        )

        val vm = OrdenesViewModel(obtenerOrdenes = { Response.success(ordenesDePrueba) })

        vm.onEstadoChange("RevisionPlaca")
        assertEquals(1, vm.uiState.value.ordenesFiltradas.size)
        assertEquals("TS-2026-0003", vm.uiState.value.ordenesFiltradas.first().codigoTracking)

        vm.onEstadoChange("Todas")
        assertEquals(3, vm.uiState.value.ordenesFiltradas.size)
    }

    @Test
    fun onBusquedaChange_filtraPorTrackingEquipoClienteOFallo() = runTest {
        SessionManager.usuarioActual = UsuarioDto(
            usuarioId = 1,
            nombreUsuario = "admin",
            nombreCompleto = "Mariela García",
            rolId = 1,
            rolNombre = "Admin",
            tecnicoId = null
        )

        val vm = OrdenesViewModel(obtenerOrdenes = { Response.success(ordenesDePrueba) })

        vm.onBusquedaChange("thinkpad")
        assertEquals(listOf(2), vm.uiState.value.ordenesFiltradas.map { it.ordenId })

        vm.onBusquedaChange("maria")
        assertEquals(listOf(1), vm.uiState.value.ordenesFiltradas.map { it.ordenId })

        vm.onBusquedaChange("bateria")
        assertEquals(listOf(3), vm.uiState.value.ordenesFiltradas.map { it.ordenId })

        vm.onBusquedaChange("ts-2026-0002")
        assertEquals(listOf(2), vm.uiState.value.ordenesFiltradas.map { it.ordenId })
    }

    @Test
    fun filtrosCombinados_estadoYBusqueda() = runTest {
        SessionManager.usuarioActual = UsuarioDto(
            usuarioId = 1,
            nombreUsuario = "admin",
            nombreCompleto = "Mariela García",
            rolId = 1,
            rolNombre = "Admin",
            tecnicoId = null
        )

        val vm = OrdenesViewModel(obtenerOrdenes = { Response.success(ordenesDePrueba) })

        vm.onEstadoChange("Recibido")
        vm.onBusquedaChange("samsung")
        assertTrue(vm.uiState.value.ordenesFiltradas.isEmpty())

        vm.onBusquedaChange("iphone")
        assertEquals(listOf(1), vm.uiState.value.ordenesFiltradas.map { it.ordenId })
    }

    @Test
    fun cargarOrdenes_conErrorServidor_muestraMensajeError() = runTest {
        val errorBody = "Internal Server Error".toResponseBody("text/plain".toMediaType())
        val vm = OrdenesViewModel(obtenerOrdenes = { Response.error(500, errorBody) })

        assertFalse(vm.uiState.value.cargando)
        assertEquals("No se pudieron cargar las órdenes (500).", vm.uiState.value.error)
    }

    @Test
    fun cargarOrdenes_conExcepcionRed_muestraErrorConexion() = runTest {
        val vm = OrdenesViewModel(obtenerOrdenes = { throw IOException("Sin internet") })

        assertFalse(vm.uiState.value.cargando)
        assertEquals("Error de conexión al consultar las órdenes.", vm.uiState.value.error)
    }

    @Test
    fun cerrarSesion_limpiaSessionManager() = runTest {
        SessionManager.usuarioActual = UsuarioDto(
            usuarioId = 3,
            nombreUsuario = "tecnico1",
            nombreCompleto = "Carlos Mendoza",
            rolId = 3,
            rolNombre = "Tecnico",
            tecnicoId = 1
        )

        val vm = OrdenesViewModel(
            obtenerOrdenes = { Response.success(emptyList()) },
            cargarAlIniciar = false
        )

        vm.cerrarSesion()

        assertFalse(SessionManager.estaAutenticado())
        assertNull(SessionManager.usuarioActual)
    }
}
