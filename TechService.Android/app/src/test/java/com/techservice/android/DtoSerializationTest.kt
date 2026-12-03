package com.techservice.android

import com.google.gson.Gson
import com.techservice.android.data.model.LoginResponseDto
import com.techservice.android.data.model.OrdenDto
import org.junit.Assert.assertEquals
import org.junit.Assert.assertTrue
import org.junit.Test

class DtoSerializationTest {

    private val gson = Gson()

    @Test
    fun deserializarLoginResponseDto_mapeaCamposCorrectamente() {
        val json = """
            {
              "exito": true,
              "mensaje": "Bienvenido/a Carlos Mendoza",
              "usuario": {
                "usuarioId": 3,
                "nombreUsuario": "tecnico1",
                "nombreCompleto": "Carlos Mendoza",
                "rolId": 3,
                "rolNombre": "Tecnico",
                "tecnicoId": 1,
                "activo": true
              }
            }
        """.trimIndent()

        val response = gson.fromJson(json, LoginResponseDto::class.java)

        assertTrue(response.exito)
        assertEquals("tecnico1", response.usuario?.nombreUsuario)
        assertEquals("Tecnico", response.usuario?.rolNombre)
        assertEquals(1, response.usuario?.tecnicoId)
    }

    @Test
    fun deserializarOrdenDto_mapeaTrackingYEstado() {
        val json = """
            {
              "ordenId": 10,
              "codigoTracking": "TS-2026-0010",
              "clienteId": 2,
              "clienteNombre": "Maria Lopez",
              "tecnicoId": 1,
              "tipoEquipoId": 1,
              "tipoEquipoNombre": "Celular",
              "estadoId": 2,
              "estadoNombre": "RevisionPlaca",
              "prioridadId": 1,
              "prioridadNombre": "Normal",
              "marcaModelo": "iPhone 14 Pro",
              "numeroSerieImei": "356938035643809",
              "falloReportado": "No enciende",
              "fechaEntregaEstimada": "2026-12-05T18:00:00Z",
              "costoManoObra": 2500.0
            }
        """.trimIndent()

        val orden = gson.fromJson(json, OrdenDto::class.java)

        assertEquals(10, orden.ordenId)
        assertEquals("TS-2026-0010", orden.codigoTracking)
        assertEquals("RevisionPlaca", orden.estadoNombre)
        assertEquals("iPhone 14 Pro", orden.marcaModelo)
        assertEquals(2500.0, orden.costoManoObra, 0.01)
    }
}