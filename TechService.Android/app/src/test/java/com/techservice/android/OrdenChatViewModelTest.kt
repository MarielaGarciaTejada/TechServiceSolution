package com.techservice.android

import com.techservice.android.data.model.HistorialEventoDto
import com.techservice.android.data.model.MensajeChatDto
import com.techservice.android.data.model.UsuarioDto
import com.techservice.android.data.session.SessionManager
import com.techservice.android.ui.chat.ChatHubClient
import com.techservice.android.ui.chat.OrdenChatViewModel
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

@OptIn(ExperimentalCoroutinesApi::class)
class OrdenChatViewModelTest {

    private val testDispatcher = UnconfinedTestDispatcher()

    private class FakeChatHubClient : ChatHubClient {
        var trackingUnido: String? = null
        var trackingDesconectado: String? = null
        val mensajesEnviados = mutableListOf<List<String>>()
        private var onMensajeCallback: ((MensajeChatDto) -> Unit)? = null
        private var onEstadoCallback: ((Boolean) -> Unit)? = null

        override suspend fun conectarYUnirse(
            codigoTracking: String,
            onMensajeRecibido: (MensajeChatDto) -> Unit,
            onEstadoConexion: (Boolean) -> Unit
        ) {
            trackingUnido = codigoTracking
            onMensajeCallback = onMensajeRecibido
            onEstadoCallback = onEstadoConexion
            onEstadoConexion(true)
        }

        override suspend fun enviarMensajeEnVivo(
            codigoTracking: String,
            autor: String,
            mensaje: String,
            origen: String
        ) {
            mensajesEnviados.add(listOf(codigoTracking, autor, mensaje, origen))
        }

        override suspend fun desconectar(codigoTracking: String) {
            trackingDesconectado = codigoTracking
        }

        fun simularMensajeEntrante(msg: MensajeChatDto) {
            onMensajeCallback?.invoke(msg)
        }
    }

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
    fun iniciarChat_cargaHistorialYConectaSignalR() = runTest {
        val fakeHub = FakeChatHubClient()
        val historial = listOf(
            HistorialEventoDto(
                eventoId = 1,
                ordenId = 10,
                origen = "Sistema",
                autor = "Sistema",
                mensaje = "Orden creada",
                fechaHora = "2026-12-04T10:00:00"
            ),
            HistorialEventoDto(
                eventoId = 2,
                ordenId = 10,
                origen = "Cliente",
                autor = "Maria Lopez",
                mensaje = "Hola, ¿cómo va mi equipo?",
                fechaHora = "2026-12-04T10:05:00"
            )
        )

        val vm = OrdenChatViewModel(
            obtenerHistorial = { Response.success(historial) },
            crearEventoHistorial = { Response.success(it) },
            signalRManager = fakeHub,
            cleanupDispatcher = testDispatcher
        )

        vm.iniciarChat(ordenId = 10, codigoTracking = "TS-2026-0010")

        val state = vm.uiState.value
        assertFalse(state.cargandoHistorial)
        assertTrue(state.conectado)
        assertNull(state.error)
        assertEquals("TS-2026-0010", fakeHub.trackingUnido)
        assertEquals(2, state.mensajes.size)
        assertEquals("Sistema", state.mensajes[0].origen)
        assertEquals("Maria Lopez", state.mensajes[1].autor)
    }

    @Test
    fun recibirMensajeSignalR_filtraPorCodigoTrackingIgnoreCase() = runTest {
        val fakeHub = FakeChatHubClient()
        val vm = OrdenChatViewModel(
            obtenerHistorial = { Response.success(emptyList()) },
            crearEventoHistorial = { Response.success(it) },
            signalRManager = fakeHub,
            cleanupDispatcher = testDispatcher
        )

        vm.iniciarChat(ordenId = 10, codigoTracking = "TS-2026-0010")

        fakeHub.simularMensajeEntrante(
            MensajeChatDto(
                codigoTracking = "ts-2026-0010",
                autor = "Maria Lopez",
                mensaje = "Mensaje válido",
                origen = "Cliente"
            )
        )
        fakeHub.simularMensajeEntrante(
            MensajeChatDto(
                codigoTracking = "TS-2026-9999",
                autor = "Otro Cliente",
                mensaje = "De otra orden",
                origen = "Cliente"
            )
        )

        assertEquals(1, vm.uiState.value.mensajes.size)
        assertEquals("Mensaje válido", vm.uiState.value.mensajes.first().mensaje)
    }

    @Test
    fun enviarMensaje_conectado_persisteEnApiYEnviaPorSignalRSinDuplicar() = runTest {
        SessionManager.usuarioActual = UsuarioDto(
            usuarioId = 3,
            nombreUsuario = "tecnico1",
            nombreCompleto = "Carlos Mendoza",
            rolId = 3,
            rolNombre = "Tecnico",
            tecnicoId = 1
        )
        val fakeHub = FakeChatHubClient()
        var eventoPersistido: HistorialEventoDto? = null

        val vm = OrdenChatViewModel(
            obtenerHistorial = { Response.success(emptyList()) },
            crearEventoHistorial = { evento ->
                eventoPersistido = evento
                Response.success(evento.copy(eventoId = 50))
            },
            signalRManager = fakeHub,
            cleanupDispatcher = testDispatcher
        )

        vm.iniciarChat(ordenId = 10, codigoTracking = "TS-2026-0010")
        vm.enviarMensaje(ordenId = 10, codigoTracking = "TS-2026-0010", texto = "  Ya cambiamos la pantalla  ")

        assertEquals("Carlos Mendoza", eventoPersistido?.autor)
        assertEquals("Tecnico", eventoPersistido?.origen)
        assertEquals("Ya cambiamos la pantalla", eventoPersistido?.mensaje)

        assertEquals(1, fakeHub.mensajesEnviados.size)
        assertEquals(
            listOf("TS-2026-0010", "Carlos Mendoza", "Ya cambiamos la pantalla", "Tecnico"),
            fakeHub.mensajesEnviados.first()
        )
        // No se agrega manualmente mientras esté conectado (evita duplicados con RecibirMensajeOrden)
        assertEquals(0, vm.uiState.value.mensajes.size)
    }

    @Test
    fun enviarMensaje_errorEnApi_noEnviaPorSignalRYMuestraError() = runTest {
        val fakeHub = FakeChatHubClient()
        val errorBody = "Bad Request".toResponseBody("text/plain".toMediaType())

        val vm = OrdenChatViewModel(
            obtenerHistorial = { Response.success(emptyList()) },
            crearEventoHistorial = { Response.error(400, errorBody) },
            signalRManager = fakeHub,
            cleanupDispatcher = testDispatcher
        )

        vm.iniciarChat(ordenId = 10, codigoTracking = "TS-2026-0010")
        vm.enviarMensaje(ordenId = 10, codigoTracking = "TS-2026-0010", texto = "Hola")

        assertTrue(fakeHub.mensajesEnviados.isEmpty())
        assertEquals("No se pudo enviar el mensaje (400).", vm.uiState.value.error)
    }

    @Test
    fun desconectar_llamaDesconectarDelHubYMarcaDesconectado() = runTest {
        val fakeHub = FakeChatHubClient()
        val vm = OrdenChatViewModel(
            obtenerHistorial = { Response.success(emptyList()) },
            crearEventoHistorial = { Response.success(it) },
            signalRManager = fakeHub,
            cleanupDispatcher = testDispatcher
        )

        vm.iniciarChat(ordenId = 10, codigoTracking = "TS-2026-0010")
        assertTrue(vm.uiState.value.conectado)

        vm.desconectar("TS-2026-0010")

        assertFalse(vm.uiState.value.conectado)
        assertEquals("TS-2026-0010", fakeHub.trackingDesconectado)
    }
}
