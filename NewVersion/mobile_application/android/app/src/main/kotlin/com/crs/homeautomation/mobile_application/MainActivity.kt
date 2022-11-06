package com.crs.homeautomation.mobile_application

import android.content.Context
import io.flutter.embedding.android.FlutterActivity
import android.content.Intent
import androidx.annotation.NonNull
import io.flutter.embedding.engine.FlutterEngine
import io.flutter.plugin.common.MethodChannel
import io.flutter.plugins.GeneratedPluginRegistrant
import android.util.Log
import manager.MQTTConnectionParams
import manager.MQTTmanager

class MainActivity : FlutterActivity() {
    private val CHANNEL = "notification"

    //    private val mqttURL = "charbelsfeir-33204.portmap.io"
//    private var mqttManager:MQTTmanager? = null
    companion object {
        lateinit var _flutterEngine: FlutterEngine

    }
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
        GeneratedPluginRegistrant.registerWith(flutterEngine);
        _flutterEngine = flutterEngine
        /*val serverURI = "tcp://" + mqttURL + ":33204"
        val topic = "stat/notification"
        var connectionParams = MQTTConnectionParams("MQTTSample",serverURI, topic,"", "")
        mqttManager = MQTTmanager(connectionParams, flutterEngine.getDartExecutor().)
        mqttManager?.connect()*/
        Log.e("TAG", "Creating the notification channel")
        MethodChannel(flutterEngine.dartExecutor.binaryMessenger, CHANNEL).setMethodCallHandler {
            // Note: this method is invoked on the main thread.
            call, result ->
            when (call.method) {
                "startExampleService" -> {
                    startService(Intent(this, NotificationService::class.java))
//                    nativeToFlutter("here", "here2")
                    result.success("Started Notification Service!")
                }
                "stopExampleService" -> {
                    stopService(Intent(this, NotificationService::class.java))
                    result.success("Stopped Notification Service!")
                }
                "applicationEntered" -> {
                    Log.e("MQTT", "application has started")
                    NotificationService.ApplicationEntered()
                }
                "applicationExited" -> {
                    Log.e("MQTT", "application has existed")
                    NotificationService.ApplicationExited()
                }
                else -> {
                    result.notImplemented()
                }
            }
        }
    }
}
