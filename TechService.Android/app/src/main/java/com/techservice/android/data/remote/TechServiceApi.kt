package com.techservice.android.data.remote

import com.techservice.android.data.model.HistorialEventoDto
import com.techservice.android.data.model.LoginRequestDto
import com.techservice.android.data.model.LoginResponseDto
import com.techservice.android.data.model.OrdenDto
import com.techservice.android.data.model.OrdenRepuestoDto
import retrofit2.Response
import retrofit2.http.Body
import retrofit2.http.GET
import retrofit2.http.Headers
import retrofit2.http.POST
import retrofit2.http.PUT
import retrofit2.http.Path

interface TechServiceApi {

    // ── Mariela Apartados ─────────────────────────────────────
    @POST("api/Usuarios/login")
    suspend fun login(@Body request: LoginRequestDto): Response<LoginResponseDto>

    @GET("api/OrdenesReparacion")
    suspend fun getOrdenes(): Response<List<OrdenDto>>

    // ── Luis Enmanuel Apartados ───────────────────────────────
    @GET("api/OrdenesReparacion/{id}")
    suspend fun getOrdenById(@Path("id") id: Int): Response<OrdenDto>

    @Headers("Content-Type: application/json")
    @PUT("api/OrdenesReparacion/{id}/estado")
    suspend fun actualizarEstadoOrden(
        @Path("id") id: Int,
        @Body nuevoEstado: String
    ): Response<Unit>

    @GET("api/OrdenRepuestos/orden/{ordenId}")
    suspend fun getRepuestosPorOrden(
        @Path("ordenId") ordenId: Int
    ): Response<List<OrdenRepuestoDto>>

    @GET("api/HistorialOrdenEventos/orden/{ordenId}")
    suspend fun getHistorialOrden(
        @Path("ordenId") ordenId: Int
    ): Response<List<HistorialEventoDto>>

    @POST("api/HistorialOrdenEventos")
    suspend fun crearEventoHistorial(
        @Body evento: HistorialEventoDto
    ): Response<HistorialEventoDto>
}