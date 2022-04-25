package com.crs.homeautomation.mobile_application

import io.flutter.embedding.android.FlutterActivity
import android.content.Intent
import androidx.annotation.NonNull
import io.flutter.embedding.engine.FlutterEngine
import io.flutter.plugin.common.MethodChannel
import io.flutter.plugins.GeneratedPluginRegistrant
import android.util.Log

class MainActivity: FlutterActivity() {
    private val CHANNEL = "notification"

    // override fun onCreate() {
    //     super.onCreate()
    //     if(Build.VERSION.SDK_INT>=Build.VERSION_CODES.O)
    //     {
    //         val notificationChannel=NotificationChannel("msgs","msgs",NotificationManager.IMPORTANCE_LOW)
    //         val notificationManager=getSystemService(Context.NOTIFICATION_SERVICE) as NotificationManager
    //         notificationManager.createNotificationChannel(notificationChannel)
    //     }
    // }

    override fun configureFlutterEngine(@NonNull flutterEngine: FlutterEngine) {
        super.configureFlutterEngine(flutterEngine)
        Log.e("TAG", "Creating the notification channel")
        MethodChannel(flutterEngine.dartExecutor.binaryMessenger, CHANNEL).setMethodCallHandler {
            // Note: this method is invoked on the main thread.
            call, result ->
            when (call.method) {
                "startExampleService" -> {
                    startService(Intent(this, NotificationService::class.java))
                    result.success("Started Notification Service!")
                }
                "stopExampleService" -> {
                    stopService(Intent(this, NotificationService::class.java))
                    result.success("Stopped Notification Service!")
                }
                else -> {
                    result.notImplemented()
                }
            }
        }
    }
}
