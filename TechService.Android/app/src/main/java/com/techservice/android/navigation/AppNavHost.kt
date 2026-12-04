package com.techservice.android.navigation

import androidx.compose.runtime.Composable
import androidx.navigation.NavType
import androidx.navigation.compose.NavHost
import androidx.navigation.compose.composable
import androidx.navigation.compose.rememberNavController
import androidx.navigation.navArgument
import com.techservice.android.ui.chat.OrdenChatScreen
import com.techservice.android.ui.detalle.OrdenDetalleScreen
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

        // Apartado 3: Detalle y Cambio de Estado (Luis Enmanuel)
        composable(
            route = "detalle/{ordenId}",
            arguments = listOf(navArgument("ordenId") { type = NavType.IntType })
        ) { backStackEntry ->
            val ordenId = backStackEntry.arguments?.getInt("ordenId") ?: 0
            OrdenDetalleScreen(
                ordenId = ordenId,
                onVolver = { navController.popBackStack() },
                onIrAlChat = { id, tracking -> navController.navigate("chat/$id/$tracking") }
            )
        }

        // Apartado 4: Chat / Historial en Tiempo Real (Luis Enmanuel)
        composable(
            route = "chat/{ordenId}/{codigoTracking}",
            arguments = listOf(
                navArgument("ordenId") { type = NavType.IntType },
                navArgument("codigoTracking") { type = NavType.StringType }
            )
        ) { backStackEntry ->
            val ordenId = backStackEntry.arguments?.getInt("ordenId") ?: 0
            val codigoTracking = backStackEntry.arguments?.getString("codigoTracking") ?: ""
            OrdenChatScreen(
                ordenId = ordenId,
                codigoTracking = codigoTracking,
                onVolver = { navController.popBackStack() }
            )
        }
    }
}