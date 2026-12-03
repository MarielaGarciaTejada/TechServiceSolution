package com.techservice.android.data.model

data class HistorialEventoDto(
    val eventoId: Int = 0,
    val ordenId: Int,
    val origen: String,   // "Tecnico", "Cliente" o "Sistema"
    val autor: String,
    val mensaje: String,
    val fechaHora: String? = null
)

data class MensajeChatDto(
    val codigoTracking: String = "",
    val autor: String = "",
    val mensaje: String = "",
    val origen: String = "",
    val fechaHora: String = ""
)

data class OrdenRepuestoDto(
    val ordenRepuestoId: Int,
    val ordenId: Int,
    val itemId: Int,
    val estadoAprobacionId: Int,
    val estadoAprobacionNombre: String = "Aprobado",
    val cantidad: Int = 1,
    val precioUnitario: Double = 0.0,
    val nombreItem: String? = null
)