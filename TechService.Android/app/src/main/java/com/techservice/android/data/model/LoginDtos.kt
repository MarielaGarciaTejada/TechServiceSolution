package com.techservice.android.data.model

data class LoginRequestDto(
    val nombreUsuario: String,
    val contrasena: String
)

data class LoginResponseDto(
    val exito: Boolean,
    val mensaje: String,
    val usuario: UsuarioDto? = null
)

data class UsuarioDto(
    val usuarioId: Int,
    val nombreUsuario: String,
    val nombreCompleto: String,
    val email: String? = null,
    val telefono: String? = null,
    val rolId: Int,
    val rolNombre: String = "",
    val tecnicoId: Int? = null,
    val tecnicoNombre: String? = null,
    val activo: Boolean = true,
    val fechaRegistro: String? = null
)