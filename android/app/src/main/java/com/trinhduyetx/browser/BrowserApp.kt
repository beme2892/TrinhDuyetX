package com.trinhduyetx.browser

import android.app.Application
import android.app.NotificationChannel
import android.app.NotificationManager
import android.os.Build

class BrowserApp : Application() {
    override fun onCreate() {
        super.onCreate()
        if (Build.VERSION.SDK_INT >= Build.VERSION_CODES.O) {
            val ch = NotificationChannel("download_channel", "Downloads", NotificationManager.IMPORTANCE_LOW)
            getSystemService(NotificationManager::class.java).createNotificationChannel(ch)
        }
    }
}