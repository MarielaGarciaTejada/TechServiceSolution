package com.techservice.android

import com.techservice.android.ui.login.LoginViewModel
import org.junit.Assert.assertEquals
import org.junit.Assert.assertFalse
import org.junit.Assert.assertNull
import org.junit.Assert.assertTrue
import org.junit.Test

class LoginViewModelTest {

    @Test
    fun iniciarSesion_conCamposVacios_muestraError() {
        val vm = LoginViewModel()

        vm.iniciarSesion()

        assertEquals("Ingresa tu usuario y contraseña.", vm.uiState.value.error)
        assertFalse(vm.uiState.value.cargando)
        assertFalse(vm.uiState.value.loginExitoso)
    }

    @Test
    fun escribirUsuario_actualizaEstadoYLimpiaError() {
        val vm = LoginViewModel()
        vm.iniciarSesion() // genera error por campos vacíos

        vm.onUsuarioChange("tecnico1")

        assertEquals("tecnico1", vm.uiState.value.nombreUsuario)
        assertNull(vm.uiState.value.error)
    }

    @Test
    fun toggleMostrarContrasena_alternaVisibilidad() {
        val vm = LoginViewModel()
        assertFalse(vm.uiState.value.mostrarContrasena)

        vm.toggleMostrarContrasena()
        assertTrue(vm.uiState.value.mostrarContrasena)

        vm.toggleMostrarContrasena()
        assertFalse(vm.uiState.value.mostrarContrasena)
    }
}