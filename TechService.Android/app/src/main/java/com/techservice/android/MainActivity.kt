package com.techservice.android

import android.os.Bundle
import androidx.activity.ComponentActivity
import androidx.activity.compose.setContent
import androidx.activity.enableEdgeToEdge
import com.techservice.android.navigation.AppNavHost
import com.techservice.android.ui.theme.TechServiceAndroidTheme

class MainActivity : ComponentActivity() {
    override fun onCreate(savedInstanceState: Bundle?) {
        super.onCreate(savedInstanceState)
        enableEdgeToEdge()
        setContent {
            TechServiceAndroidTheme {
                AppNavHost()
            }
        }
    }
}