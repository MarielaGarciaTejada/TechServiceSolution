package com.techservice.android.ui.detalle

import androidx.compose.foundation.layout.Arrangement
import androidx.compose.foundation.layout.Box
import androidx.compose.foundation.layout.Column
import androidx.compose.foundation.layout.ExperimentalLayoutApi
import androidx.compose.foundation.layout.FlowRow
import androidx.compose.foundation.layout.Row
import androidx.compose.foundation.layout.Spacer
import androidx.compose.foundation.layout.fillMaxSize
import androidx.compose.foundation.layout.fillMaxWidth
import androidx.compose.foundation.layout.height
import androidx.compose.foundation.layout.padding
import androidx.compose.foundation.layout.size
import androidx.compose.foundation.layout.width
import androidx.compose.foundation.rememberScrollState
import androidx.compose.foundation.shape.RoundedCornerShape
import androidx.compose.foundation.verticalScroll
import androidx.compose.material.icons.Icons
import androidx.compose.material.icons.automirrored.filled.ArrowBack
import androidx.compose.material.icons.automirrored.filled.Chat
import androidx.compose.material.icons.filled.Build
import androidx.compose.material.icons.filled.CheckCircle
import androidx.compose.material.icons.filled.Close
import androidx.compose.material.icons.filled.Refresh
import androidx.compose.material3.AssistChip
import androidx.compose.material3.AssistChipDefaults
import androidx.compose.material3.Button
import androidx.compose.material3.Card
import androidx.compose.material3.CardDefaults
import androidx.compose.material3.CircularProgressIndicator
import androidx.compose.material3.DropdownMenuItem
import androidx.compose.material3.ExperimentalMaterial3Api
import androidx.compose.material3.ExposedDropdownMenuAnchorType
import androidx.compose.material3.ExposedDropdownMenuBox
import androidx.compose.material3.ExposedDropdownMenuDefaults
import androidx.compose.material3.HorizontalDivider
import androidx.compose.material3.Icon
import androidx.compose.material3.IconButton
import androidx.compose.material3.MaterialTheme
import androidx.compose.material3.OutlinedButton
import androidx.compose.material3.OutlinedTextField
import androidx.compose.material3.Scaffold
import androidx.compose.material3.Surface
import androidx.compose.material3.Text
import androidx.compose.material3.TopAppBar
import androidx.compose.material3.TopAppBarDefaults
import androidx.compose.runtime.Composable
import androidx.compose.runtime.LaunchedEffect
import androidx.compose.runtime.collectAsState
import androidx.compose.runtime.getValue
import androidx.compose.runtime.mutableStateOf
import androidx.compose.runtime.remember
import androidx.compose.runtime.setValue
import androidx.compose.ui.Alignment
import androidx.compose.ui.Modifier
import androidx.compose.ui.graphics.Color
import androidx.compose.ui.text.font.FontWeight
import androidx.compose.ui.unit.dp
import androidx.lifecycle.viewmodel.compose.viewModel
import com.techservice.android.data.model.OrdenDto
import com.techservice.android.data.model.OrdenRepuestoDto
import java.util.Locale

@OptIn(ExperimentalMaterial3Api::class)
@Composable
fun OrdenDetalleScreen(
    ordenId: Int,
    onVolver: () -> Unit,
    onIrAlChat: (Int, String) -> Unit,
    viewModel: OrdenDetalleViewModel = viewModel()
) {
    val uiState by viewModel.uiState.collectAsState()

    LaunchedEffect(ordenId) {
        viewModel.cargarOrden(ordenId)
    }

    Scaffold(
        topBar = {
            TopAppBar(
                title = {
                    Column {
                        Text(
                            text = uiState.orden?.codigoTracking?.takeIf { it.isNotBlank() }
                                ?: "Orden #$ordenId",
                            fontWeight = FontWeight.Bold
                        )
                        uiState.orden?.marcaModelo?.takeIf { it.isNotBlank() }?.let { equipo ->
                            Text(
                                text = equipo,
                                style = MaterialTheme.typography.bodySmall,
                                color = MaterialTheme.colorScheme.onPrimaryContainer.copy(alpha = 0.8f)
                            )
                        }
                    }
                },
                navigationIcon = {
                    IconButton(onClick = onVolver) {
                        Icon(
                            imageVector = Icons.AutoMirrored.Filled.ArrowBack,
                            contentDescription = "Volver"
                        )
                    }
                },
                actions = {
                    IconButton(onClick = { viewModel.cargarOrden(ordenId) }) {
                        Icon(
                            imageVector = Icons.Default.Refresh,
                            contentDescription = "Actualizar"
                        )
                    }
                },
                colors = TopAppBarDefaults.topAppBarColors(
                    containerColor = MaterialTheme.colorScheme.primaryContainer,
                    titleContentColor = MaterialTheme.colorScheme.onPrimaryContainer
                )
            )
        }
    ) { innerPadding ->
        when {
            uiState.cargando && uiState.orden == null -> {
                Box(
                    modifier = Modifier
                        .fillMaxSize()
                        .padding(innerPadding),
                    contentAlignment = Alignment.Center
                ) {
                    CircularProgressIndicator()
                }
            }

            uiState.error != null && uiState.orden == null -> {
                Column(
                    modifier = Modifier
                        .fillMaxSize()
                        .padding(innerPadding)
                        .padding(24.dp),
                    verticalArrangement = Arrangement.Center,
                    horizontalAlignment = Alignment.CenterHorizontally
                ) {
                    Text(
                        text = uiState.error!!,
                        color = MaterialTheme.colorScheme.error
                    )
                    Spacer(modifier = Modifier.height(12.dp))
                    Button(onClick = { viewModel.cargarOrden(ordenId) }) {
                        Text("Reintentar")
                    }
                }
            }

            uiState.orden != null -> {
                val orden = uiState.orden!!
                Column(
                    modifier = Modifier
                        .fillMaxSize()
                        .padding(innerPadding)
                        .verticalScroll(rememberScrollState())
                        .padding(16.dp),
                    verticalArrangement = Arrangement.spacedBy(16.dp)
                ) {
                    FichaTecnicaCard(orden = orden)

                    if (uiState.repuestos.isNotEmpty()) {
                        RepuestosCard(repuestos = uiState.repuestos)
                    }

                    SelectorEstadoCard(
                        estadoSeleccionado = uiState.estadoSeleccionado,
                        guardandoEstado = uiState.guardandoEstado,
                        mensajeExito = uiState.mensajeExito,
                        error = uiState.error,
                        onEstadoSelected = viewModel::onEstadoSeleccionadoChange,
                        onGuardarEstado = {
                            viewModel.actualizarEstado(orden.ordenId, uiState.estadoSeleccionado)
                        }
                    )

                    Button(
                        onClick = { onIrAlChat(orden.ordenId, orden.codigoTracking) },
                        modifier = Modifier
                            .fillMaxWidth()
                            .height(52.dp),
                        shape = RoundedCornerShape(12.dp)
                    ) {
                        Icon(
                            imageVector = Icons.AutoMirrored.Filled.Chat,
                            contentDescription = null
                        )
                        Spacer(modifier = Modifier.width(8.dp))
                        Text(
                            text = "Chat / Historial con el Cliente",
                            fontWeight = FontWeight.SemiBold
                        )
                    }
                }
            }
        }
    }
}

@OptIn(ExperimentalLayoutApi::class)
@Composable
private fun FichaTecnicaCard(orden: OrdenDto) {
    val colorEstado = obtenerColorEstado(orden.estadoNombre)

    Card(
        modifier = Modifier.fillMaxWidth(),
        shape = RoundedCornerShape(14.dp),
        elevation = CardDefaults.cardElevation(defaultElevation = 3.dp)
    ) {
        Column(
            modifier = Modifier
                .fillMaxWidth()
                .padding(16.dp),
            verticalArrangement = Arrangement.spacedBy(10.dp)
        ) {
            Row(
                modifier = Modifier.fillMaxWidth(),
                horizontalArrangement = Arrangement.SpaceBetween,
                verticalAlignment = Alignment.CenterVertically
            ) {
                Text(
                    text = "Ficha Técnica",
                    style = MaterialTheme.typography.titleMedium,
                    fontWeight = FontWeight.Bold
                )
                Surface(
                    color = colorEstado.copy(alpha = 0.15f),
                    shape = RoundedCornerShape(50)
                ) {
                    Text(
                        text = etiquetaAmigableEstado(orden.estadoNombre),
                        color = colorEstado,
                        style = MaterialTheme.typography.labelMedium,
                        fontWeight = FontWeight.SemiBold,
                        modifier = Modifier.padding(horizontal = 10.dp, vertical = 4.dp)
                    )
                }
            }

            HorizontalDivider()

            DatoDetalleRow(
                etiqueta = "Prioridad",
                valor = orden.prioridadNombre.ifBlank { "Normal" },
                resaltado = orden.prioridadNombre.contains("Express", ignoreCase = true)
            )
            DatoDetalleRow(
                etiqueta = "Equipo",
                valor = orden.marcaModelo.ifBlank { "No especificado" }
            )
            DatoDetalleRow(
                etiqueta = "Tipo de equipo",
                valor = orden.tipoEquipoNombre.ifBlank { "No especificado" }
            )
            DatoDetalleRow(
                etiqueta = "Cliente",
                valor = orden.clienteNombre?.takeIf { it.isNotBlank() } ?: "Cliente #${orden.clienteId}"
            )
            DatoDetalleRow(
                etiqueta = "Teléfono",
                valor = orden.clienteTelefono?.takeIf { it.isNotBlank() } ?: "No registrado"
            )
            DatoDetalleRow(
                etiqueta = "IMEI / Serie",
                valor = orden.numeroSerieImei.ifBlank { "No registrado" }
            )
            DatoDetalleRow(
                etiqueta = "PIN de desbloqueo",
                valor = orden.pinDesbloqueo?.takeIf { it.isNotBlank() } ?: "Sin PIN"
            )

            Column(verticalArrangement = Arrangement.spacedBy(4.dp)) {
                Text(
                    text = "Fallo reportado",
                    style = MaterialTheme.typography.labelMedium,
                    color = MaterialTheme.colorScheme.onSurfaceVariant
                )
                Text(
                    text = orden.falloReportado.ifBlank { "Sin descripción" },
                    style = MaterialTheme.typography.bodyMedium
                )
            }

            Column(verticalArrangement = Arrangement.spacedBy(6.dp)) {
                Text(
                    text = "Condición de ingreso",
                    style = MaterialTheme.typography.labelMedium,
                    color = MaterialTheme.colorScheme.onSurfaceVariant
                )
                FlowRow(
                    horizontalArrangement = Arrangement.spacedBy(8.dp),
                    verticalArrangement = Arrangement.spacedBy(6.dp)
                ) {
                    ChipIngreso(label = "Enciende", activo = orden.ingresoEnciende)
                    ChipIngreso(label = "Pantalla rota", activo = orden.ingresoPantallaRota, esAlerta = true)
                    ChipIngreso(label = "Mojado", activo = orden.ingresoMojado, esAlerta = true)
                    ChipIngreso(label = "Cargador", activo = orden.ingresoDejaCargador)
                }
            }
        }
    }
}

@Composable
private fun DatoDetalleRow(
    etiqueta: String,
    valor: String,
    resaltado: Boolean = false
) {
    Row(
        modifier = Modifier.fillMaxWidth(),
        horizontalArrangement = Arrangement.SpaceBetween,
        verticalAlignment = Alignment.Top
    ) {
        Text(
            text = etiqueta,
            style = MaterialTheme.typography.bodySmall,
            color = MaterialTheme.colorScheme.onSurfaceVariant,
            modifier = Modifier.weight(0.42f)
        )
        Text(
            text = valor,
            style = MaterialTheme.typography.bodyMedium,
            fontWeight = if (resaltado) FontWeight.Bold else FontWeight.Medium,
            color = if (resaltado) Color(0xFFD97706) else MaterialTheme.colorScheme.onSurface,
            modifier = Modifier.weight(0.58f)
        )
    }
}

@Composable
private fun ChipIngreso(
    label: String,
    activo: Boolean,
    esAlerta: Boolean = false
) {
    val activeColor = if (esAlerta) Color(0xFFB45309) else Color(0xFF15803D)
    val containerColor = if (activo) {
        activeColor.copy(alpha = 0.14f)
    } else {
        MaterialTheme.colorScheme.surfaceVariant.copy(alpha = 0.5f)
    }
    val contentColor = if (activo) activeColor else MaterialTheme.colorScheme.onSurfaceVariant

    AssistChip(
        onClick = {},
        label = {
            Text(
                text = "$label: ${if (activo) "Sí" else "No"}",
                style = MaterialTheme.typography.labelSmall,
                fontWeight = if (activo) FontWeight.SemiBold else FontWeight.Normal
            )
        },
        leadingIcon = {
            Icon(
                imageVector = if (activo) Icons.Default.CheckCircle else Icons.Default.Close,
                contentDescription = null,
                modifier = Modifier.size(16.dp),
                tint = contentColor
            )
        },
        colors = AssistChipDefaults.assistChipColors(
            containerColor = containerColor,
            labelColor = contentColor
        )
    )
}

@Composable
private fun RepuestosCard(repuestos: List<OrdenRepuestoDto>) {
    Card(
        modifier = Modifier.fillMaxWidth(),
        shape = RoundedCornerShape(14.dp),
        elevation = CardDefaults.cardElevation(defaultElevation = 2.dp)
    ) {
        Column(
            modifier = Modifier
                .fillMaxWidth()
                .padding(16.dp),
            verticalArrangement = Arrangement.spacedBy(8.dp)
        ) {
            Row(verticalAlignment = Alignment.CenterVertically) {
                Icon(
                    imageVector = Icons.Default.Build,
                    contentDescription = null,
                    modifier = Modifier.size(18.dp),
                    tint = MaterialTheme.colorScheme.primary
                )
                Spacer(modifier = Modifier.width(8.dp))
                Text(
                    text = "Repuestos (${repuestos.size})",
                    style = MaterialTheme.typography.titleSmall,
                    fontWeight = FontWeight.Bold
                )
            }
            HorizontalDivider()
            repuestos.forEach { repuesto ->
                Row(
                    modifier = Modifier.fillMaxWidth(),
                    horizontalArrangement = Arrangement.SpaceBetween,
                    verticalAlignment = Alignment.CenterVertically
                ) {
                    Column(modifier = Modifier.weight(1f)) {
                        Text(
                            text = repuesto.nombreItem?.takeIf { it.isNotBlank() }
                                ?: "Repuesto #${repuesto.itemId}",
                            style = MaterialTheme.typography.bodyMedium,
                            fontWeight = FontWeight.Medium
                        )
                        Text(
                            text = "Cantidad: ${repuesto.cantidad} · ${repuesto.estadoAprobacionNombre}",
                            style = MaterialTheme.typography.bodySmall,
                            color = MaterialTheme.colorScheme.onSurfaceVariant
                        )
                    }
                    Text(
                        text = String.format(Locale.US, "$%.2f", repuesto.precioUnitario * repuesto.cantidad),
                        style = MaterialTheme.typography.bodyMedium,
                        fontWeight = FontWeight.SemiBold
                    )
                }
            }
        }
    }
}

@OptIn(ExperimentalMaterial3Api::class)
@Composable
private fun SelectorEstadoCard(
    estadoSeleccionado: String,
    guardandoEstado: Boolean,
    mensajeExito: String?,
    error: String?,
    onEstadoSelected: (String) -> Unit,
    onGuardarEstado: () -> Unit
) {
    var expandido by remember { mutableStateOf(false) }

    Card(
        modifier = Modifier.fillMaxWidth(),
        shape = RoundedCornerShape(14.dp),
        elevation = CardDefaults.cardElevation(defaultElevation = 3.dp)
    ) {
        Column(
            modifier = Modifier
                .fillMaxWidth()
                .padding(16.dp),
            verticalArrangement = Arrangement.spacedBy(12.dp)
        ) {
            Text(
                text = "Actualizar Estado de la Orden",
                style = MaterialTheme.typography.titleMedium,
                fontWeight = FontWeight.Bold
            )

            ExposedDropdownMenuBox(
                expanded = expandido,
                onExpandedChange = { if (!guardandoEstado) expandido = !expandido }
            ) {
                OutlinedTextField(
                    value = etiquetaAmigableEstado(estadoSeleccionado),
                    onValueChange = {},
                    readOnly = true,
                    label = { Text("Estado") },
                    trailingIcon = {
                        ExposedDropdownMenuDefaults.TrailingIcon(expanded = expandido)
                    },
                    modifier = Modifier
                        .fillMaxWidth()
                        .menuAnchor(ExposedDropdownMenuAnchorType.PrimaryNotEditable)
                )

                ExposedDropdownMenu(
                    expanded = expandido,
                    onDismissRequest = { expandido = false }
                ) {
                    ESTADOS_ORDEN_VALIDOS.forEach { opcion ->
                        DropdownMenuItem(
                            text = { Text(opcion.etiqueta) },
                            onClick = {
                                onEstadoSelected(opcion.valorApi)
                                expandido = false
                            }
                        )
                    }
                }
            }

            if (mensajeExito != null) {
                Surface(
                    color = Color(0xFF15803D).copy(alpha = 0.12f),
                    shape = RoundedCornerShape(10.dp),
                    modifier = Modifier.fillMaxWidth()
                ) {
                    Text(
                        text = mensajeExito,
                        color = Color(0xFF15803D),
                        style = MaterialTheme.typography.bodySmall,
                        fontWeight = FontWeight.Medium,
                        modifier = Modifier.padding(12.dp)
                    )
                }
            }

            if (error != null) {
                Surface(
                    color = MaterialTheme.colorScheme.errorContainer,
                    shape = RoundedCornerShape(10.dp),
                    modifier = Modifier.fillMaxWidth()
                ) {
                    Text(
                        text = error,
                        color = MaterialTheme.colorScheme.onErrorContainer,
                        style = MaterialTheme.typography.bodySmall,
                        modifier = Modifier.padding(12.dp)
                    )
                }
            }

            OutlinedButton(
                onClick = onGuardarEstado,
                enabled = !guardandoEstado && estadoSeleccionado.isNotBlank(),
                modifier = Modifier
                    .fillMaxWidth()
                    .height(48.dp),
                shape = RoundedCornerShape(12.dp)
            ) {
                if (guardandoEstado) {
                    CircularProgressIndicator(
                        modifier = Modifier.size(18.dp),
                        strokeWidth = 2.dp
                    )
                    Spacer(modifier = Modifier.width(8.dp))
                    Text("Guardando...")
                } else {
                    Text(
                        text = "Guardar Estado",
                        fontWeight = FontWeight.SemiBold
                    )
                }
            }
        }
    }
}

private fun obtenerColorEstado(estado: String): Color = when (estado) {
    "Reparado", "Entregado" -> Color(0xFF15803D)
    "RevisionPlaca", "CambioPieza", "PruebasEncendido" -> Color(0xFF1D4ED8)
    "EsperandoAprobacion" -> Color(0xFFB45309)
    else -> Color(0xFF475569)
}
