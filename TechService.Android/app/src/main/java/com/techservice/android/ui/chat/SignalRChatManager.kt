package com.techservice.android.ui.chat

import com.microsoft.signalr.HubConnection
import com.microsoft.signalr.HubConnectionBuilder
import com.microsoft.signalr.HubConnectionState
import com.techservice.android.data.model.MensajeChatDto
import com.techservice.android.data.remote.RetrofitClient
import kotlinx.coroutines.Dispatchers
import kotlinx.coroutines.withContext

interface ChatHubClient {
    suspend fun conectarYUnirse(
        codigoTracking: String,
        onMensajeRecibido: (MensajeChatDto) -> Unit,
        onEstadoConexion: (Boolean) -> Unit
    )

    suspend fun enviarMensajeEnVivo(
        codigoTracking: String,
        autor: String,
        mensaje: String,
        origen: String = "Tecnico"
    )

    suspend fun desconectar(codigoTracking: String)
}

class SignalRChatManager(
    private val hubUrl: String = RetrofitClient.HUB_URL
) : ChatHubClient {
    private var hubConnection: HubConnection? = null

    override suspend fun conectarYUnirse(
        codigoTracking: String,
        onMensajeRecibido: (MensajeChatDto) -> Unit,
        onEstadoConexion: (Boolean) -> Unit
    ) = withContext(Dispatchers.IO) {
        try {
            val connection = HubConnectionBuilder.create(hubUrl).build()

            connection.on(
                "RecibirMensajeOrden",
                { msg -> onMensajeRecibido(msg) },
                MensajeChatDto::class.java
            )

            connection.onClosed { onEstadoConexion(false) }

            connection.start().blockingAwait()
            connection.send("UnirseAOrden", codigoTracking)

            hubConnection = connection
            onEstadoConexion(true)
        } catch (_: Exception) {
            onEstadoConexion(false)
        }
    }

    override suspend fun enviarMensajeEnVivo(
        codigoTracking: String,
        autor: String,
        mensaje: String,
        origen: String
    ) = withContext(Dispatchers.IO) {
        val conn = hubConnection
        if (conn != null && conn.connectionState == HubConnectionState.CONNECTED) {
            conn.send("EnviarMensajeOrden", codigoTracking, autor, mensaje, origen)
        }
    }

    override suspend fun desconectar(codigoTracking: String) = withContext(Dispatchers.IO) {
        try {
            hubConnection?.let { conn ->
                if (conn.connectionState == HubConnectionState.CONNECTED) {
                    conn.send("SalirDeOrden", codigoTracking)
                }
                conn.stop().blockingAwait()
            }
        } catch (_: Exception) {
        }
        hubConnection = null
    }
}
