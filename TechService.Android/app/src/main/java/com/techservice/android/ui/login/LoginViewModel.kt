package com.techservice.android.ui.login

import androidx.lifecycle.ViewModel
import androidx.lifecycle.viewModelScope
import com.techservice.android.data.model.LoginRequestDto
import com.techservice.android.data.remote.RetrofitClient
import com.techservice.android.data.session.SessionManager
import kotlinx.coroutines.flow.MutableStateFlow
import kotlinx.coroutines.flow.StateFlow
import kotlinx.coroutines.flow.asStateFlow
import kotlinx.coroutines.flow.update
import kotlinx.coroutines.launch

data class LoginUiState(
    val nombreUsuario: String = "",
    val contrasena: String = "",
    val mostrarContrasena: Boolean = false,
    val cargando: Boolean = false,
    val error: String? = null,
    val loginExitoso: Boolean = false
)

class LoginViewModel : ViewModel() {

    private val _uiState = MutableStateFlow(LoginUiState())
    val uiState: StateFlow<LoginUiState> = _uiState.asStateFlow()

    fun onUsuarioChange(valor: String) {
        _uiState.update { it.copy(nombreUsuario = valor, error = null) }
    }

    fun onContrasenaChange(valor: String) {
        _uiState.update { it.copy(contrasena = valor, error = null) }
    }

    fun toggleMostrarContrasena() {
        _uiState.update { it.copy(mostrarContrasena = !it.mostrarContrasena) }
    }

    fun iniciarSesion() {
        val usuario = _uiState.value.nombreUsuario.trim()
        val clave = _uiState.value.contrasena

        if (usuario.isEmpty() || clave.isEmpty()) {
            _uiState.update { it.copy(error = "Ingresa tu usuario y contraseña.") }
            return
        }

        viewModelScope.launch {
            _uiState.update { it.copy(cargando = true, error = null) }
            try {
                val response = RetrofitClient.api.login(
                    LoginRequestDto(nombreUsuario = usuario, contrasena = clave)
                )

                if (response.isSuccessful) {
                    val body = response.body()
                    val user = body?.usuario

                    if (body?.exito == true && user != null) {
                        val rolValido = user.rolNombre.equals("Tecnico", ignoreCase = true) ||
                                user.rolNombre.equals("Admin", ignoreCase = true)

                        if (!rolValido) {
                            _uiState.update {
                                it.copy(
                                    cargando = false,
                                    error = "Acceso restringido: esta app es para Técnicos o Administradores."
                                )
                            }
                            return@launch
                        }

                        SessionManager.usuarioActual = user
                        _uiState.update { it.copy(cargando = false, loginExitoso = true) }
                    } else {
                        _uiState.update {
                            it.copy(
                                cargando = false,
                                error = body?.mensaje ?: "No se pudo iniciar sesión."
                            )
                        }
                    }
                } else if (response.code() == 401) {
                    _uiState.update {
                        it.copy(
                            cargando = false,
                            error = "Credenciales incorrectas o usuario inactivo."
                        )
                    }
                } else {
                    _uiState.update {
                        it.copy(
                            cargando = false,
                            error = "Error del servidor (${response.code()}). Inténtalo de nuevo."
                        )
                    }
                }
            } catch (e: Exception) {
                _uiState.update {
                    it.copy(
                        cargando = false,
                        error = "Error de conexión: verifica tu internet."
                    )
                }
            }
        }
    }

    fun consumirNavegacion() {
        _uiState.update { it.copy(loginExitoso = false) }
    }
}