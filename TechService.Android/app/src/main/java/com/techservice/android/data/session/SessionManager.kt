package com.techservice.android.data.session

import com.techservice.android.data.model.UsuarioDto

object SessionManager {
    var usuarioActual: UsuarioDto? = null

    fun estaAutenticado(): Boolean = usuarioActual != null

    fun cerrarSesion() {
        usuarioActual = null
    }
}