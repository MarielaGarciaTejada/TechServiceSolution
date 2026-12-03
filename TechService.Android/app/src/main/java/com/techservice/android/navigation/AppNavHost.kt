package com.techservice.android.navigation

import androidx.compose.foundation.layout.Arrangement
import androidx.compose.foundation.layout.Column
import androidx.compose.foundation.layout.Spacer
import androidx.compose.foundation.layout.fillMaxSize
import androidx.compose.foundation.layout.height
import androidx.compose.foundation.layout.padding
import androidx.compose.material3.Button
import androidx.compose.material3.MaterialTheme
import androidx.compose.material3.Text
import androidx.compose.runtime.Composable
import androidx.compose.ui.Alignment
import androidx.compose.ui.Modifier
import androidx.compose.ui.unit.dp
import androidx.navigation.NavType
import androidx.navigation.compose.NavHost
import androidx.navigation.compose.composable
import androidx.navigation.compose.rememberNavController
import androidx.navigation.navArgument
import com.techservice.android.ui.login.LoginScreen
import com.techservice.android.ui.ordenes.OrdenesScreen

@Composable
fun AppNavHost() {
    val navController = rememberNavController()

    NavHost(
        navController = navController,
        startDestination = "login"
    ) {
        // Apartado 1: Login (Mariela)
        composable("login") {
            LoginScreen(
                onLoginExitoso = {
                    navController.navigate("ordenes") {
                        popUpTo("login") { inclusive = true }
                    }
                }
            )
        }

        // Apartado 2: Lista de Órdenes del Técnico (Mariela)
        composable("ordenes") {
            OrdenesScreen(
                onOrdenClick = { ordenId ->
                    navController.navigate("detalle/$ordenId")
                },
                onCerrarSesion = {
                    navController.navigate("login") {
                        popUpTo("ordenes") { inclusive = true }
                    }
                }
            )
        }

        // Apartado 3: Detalle y Cambio de Estado (Luis Enmanuel reemplazará este placeholder)
        composable(
            route = "detalle/{ordenId}",
            arguments = listOf(navArgument("ordenId") { type = NavType.IntType })
        ) { backStackEntry ->
            val ordenId = backStackEntry.arguments?.getInt("ordenId") ?: 0
            PlaceholderScreen(
                titulo = "Apartado 3: Detalle de Orden #$ordenId",
                subtitulo = "Módulo asignado a Luis Enmanuel",
                onVolver = { navController.popBackStack() }
            )
        }

        // Apartado 4: Chat / Historial en Tiempo Real (Luis Enmanuel reemplazará este placeholder)
        composable(
            route = "chat/{ordenId}/{codigoTracking}",
            arguments = listOf(
                navArgument("ordenId") { type = NavType.IntType },
                navArgument("codigoTracking") { type = NavType.StringType }
            )
        ) { backStackEntry ->
            val codigoTracking = backStackEntry.arguments?.getString("codigoTracking") ?: ""
            PlaceholderScreen(
                titulo = "Apartado 4: Chat de $codigoTracking",
                subtitulo = "Módulo asignado a Luis Enmanuel",
                onVolver = { navController.popBackStack() }
            )
        }
    }
}

@Composable
private fun PlaceholderScreen(
    titulo: String,
    subtitulo: String,
    onVolver: () -> Unit
) {
    Column(
        modifier = Modifier
            .fillMaxSize()
            .padding(24.dp),
        verticalArrangement = Arrangement.Center,
        horizontalAlignment = Alignment.CenterHorizontally
    ) {
        Text(text = titulo, style = MaterialTheme.typography.titleLarge)
        Spacer(modifier = Modifier.height(8.dp))
        Text(text = subtitulo, style = MaterialTheme.typography.bodyMedium)
        Spacer(modifier = Modifier.height(20.dp))
        Button(onClick = onVolver) {
            Text("Volver a Mis Órdenes")
        }
    }
}