package com.techservice.android

import com.techservice.android.data.model.UsuarioDto
import com.techservice.android.data.session.SessionManager
import org.junit.After
import org.junit.Assert.assertEquals
import org.junit.Assert.assertFalse
import org.junit.Assert.assertNull
import org.junit.Assert.assertTrue
import org.junit.Before
import org.junit.Test

class SessionManagerTest {

    @Before
    fun setUp() {
        SessionManager.cerrarSesion()
    }

    @After
    fun tearDown() {
        SessionManager.cerrarSesion()
    }

    @Test
    fun estadoInicial_noEstaAutenticado() {
        assertFalse(SessionManager.estaAutenticado())
        assertNull(SessionManager.usuarioActual)
    }

    @Test
    fun asignarUsuario_marcaAutenticado() {
        val usuario = UsuarioDto(
            usuarioId = 3,
            nombreUsuario = "tecnico1",
            nombreCompleto = "Carlos Mendoza",
            rolId = 3,
            rolNombre = "Tecnico",
            tecnicoId = 1
        )

        SessionManager.usuarioActual = usuario

        assertTrue(SessionManager.estaAutenticado())
        assertEquals("Carlos Mendoza", SessionManager.usuarioActual?.nombreCompleto)
        assertEquals(1, SessionManager.usuarioActual?.tecnicoId)
    }

    @Test
    fun cerrarSesion_limpiaUsuarioActual() {
        SessionManager.usuarioActual = UsuarioDto(
            usuarioId = 1,
            nombreUsuario = "admin",
            nombreCompleto = "Mariela García",
            rolId = 1,
            rolNombre = "Admin"
        )

        SessionManager.cerrarSesion()

        assertFalse(SessionManager.estaAutenticado())
        assertNull(SessionManager.usuarioActual)
    }
}