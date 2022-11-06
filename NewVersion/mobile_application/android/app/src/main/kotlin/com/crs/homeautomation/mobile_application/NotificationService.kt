package com.crs.homeautomation.mobile_application

import android.app.Notification
import android.app.NotificationChannel
import android.app.NotificationManager
import android.app.Service
import android.content.ContentResolver
import android.content.Context
import android.content.Intent
import android.graphics.Color
import android.media.AudioAttributes
import android.net.Uri
import android.net.wifi.WifiManager
import android.os.Build
import android.os.Handler
import android.os.IBinder
import android.os.Looper
import android.speech.tts.TextToSpeech
import android.util.Log
import android.widget.Toast
import androidx.annotation.RequiresApi
import androidx.core.app.NotificationCompat
import com.crs.homeautomation.mobile_application.models.ApplianceModel
import com.crs.homeautomation.mobile_application.models.GenericModel
import com.crs.homeautomation.mobile_application.models.NotificationModel
import com.fasterxml.jackson.databind.DeserializationFeature
import com.fasterxml.jackson.databind.ObjectMapper
import com.fasterxml.jackson.module.kotlin.readValue
import com.fasterxml.jackson.module.kotlin.registerKotlinModule
import io.flutter.embedding.engine.*
import io.flutter.embedding.engine.dart.DartExecutor
import io.flutter.embedding.engine.plugins.*
import io.flutter.plugin.common.*
import manager.MQTTConnectionParams
import manager.MQTTmanager
import info.mqtt.android.service.MqttAndroidClient
//import org.eclipse.paho.android.service.MqttAndroidClient
import org.eclipse.paho.client.mqttv3.*
import java.time.LocalDateTime
import java.util.*

//import kotlinx.serialization.*
//import kotlinx.serialization.json.Json
//import org.jetbrains.kotlin.

class NotificationService : Service(), EventChannel.StreamHandler, MethodChannel.MethodCallHandler, TextToSpeech.OnInitListener {
    val notificationId = 1
    var serviceRunning = false
    lateinit var builder: NotificationCompat.Builder
    lateinit var channel: NotificationChannel
    lateinit var manager: NotificationManager
    private val mqttURL = "charbelsfeir-33204.portmap.io"
    private val mqttPort = 33204
    private val SOLACE_CONNECTION_TIMEOUT = 10

    private val SOLACE_CONNECTION_KEEP_ALIVE_INTERVAL = 60

    private val SOLACE_CONNECTION_CLEAN_SESSION = true

    private val SOLACE_CONNECTION_RECONNECT = true
    private var mqttManager: MQTTmanager? = null
    private val CHANNEL = "notification"
    private val NOTIF_CHANNEL = "notif_channel"
    private var eventSink: EventChannel.EventSink? = null
    private var messageChannel: EventChannel? = null
    private var tts: TextToSpeech? = null
    private var isHourSpoken = false

    companion object {
        private val topicsToBeSubscribed: ArrayList<String> = ArrayList<String>()
        private lateinit var mqttClient: MqttAndroidClient
        private val TAG = "MQTT-CLIENT"
        private var isWriredStatSubscribed = false
        fun ApplicationEntered() {
            topicsToBeSubscribed.add("stat/wired/+/POWER")
            isWriredStatSubscribed = true
        }

        fun ApplicationExited() {
            topicsToBeSubscribed.remove("stat/wired/+/POWER")
//            Log.e("MQTT", "Unsubscribing the topic " + "stat/wired/+/POWER")
//            mqttManager?.unsubscribe("stat/wired/+/POWER")
//            isWriredStatSubscribed = false
        }

        fun unsubscribe(topic: String) {
            try {
//                Toast.makeText(NotificationService::class.java, "MQTT: unsubscribing topic "+topic, Toast.LENGTH_LONG).show()
                mqttClient.unsubscribe(topic, null, object : IMqttActionListener {
                    override fun onSuccess(asyncActionToken: IMqttToken?) {
                        Log.e(TAG, "Unsubscribed to $topic")
                    }

                    override fun onFailure(asyncActionToken: IMqttToken?, exception: Throwable?) {
                        Log.e(TAG, "Failed to unsubscribe $topic")
                    }
                })
            } catch (e: MqttException) {
                e.printStackTrace()
            }
        }
    }

    override fun onCreate() {
        super.onCreate()
        tts = TextToSpeech(this, this)
        Log.d("TAG", "On create notification service");
        serviceRunning = true
        startForeground()
        createMethodChannel()
        val mainHandler = Handler(Looper.getMainLooper())

        mainHandler.post(object : Runnable {
            override fun run() {
                if (serviceRunning == true) {
                    if (mqttManager?.isConnected() == false) {
                        connectToMqtt()
                    }
                    /*if(!isHourSpoken && Calendar.getInstance().time.minutes==0)
                    {
                        isHourSpoken = true
                        val currentHour = Calendar.getInstance().time.hours
                        if(currentHour <= 7)
                        {
//                            val hourToBeSpoken : String
                            /*if(currentHour<=12)
                            {*/
                              val  hourToBeSpoken = "It's "+Calendar.getInstance().time.hours.toString()+" O'clock"
                            //}
                            /*else{
                                hourToBeSpoken = "It's "+(Calendar.getInstance().time.hours -12).toString()+" PM"
                            }*/
                            speakOut(hourToBeSpoken)
                        }
                    }
                    if(Calendar.getInstance().time.minutes!=0)
                    {
                        isHourSpoken = false
                    }*/
                    //                    updateNotification("I got updated!")
                }
                Log.e("Timer", "Running")
                mainHandler.postDelayed(this, 5000)
            }
        })
    }

    override fun onDestroy() {
        super.onDestroy()
        serviceRunning = false
        mqttManager?.disconnect()
    }

    override fun onListen(arguments: Any?, eventSink: EventChannel.EventSink?) {
        Log.e("Event Channel", "Flutter is listening to this event channel")
        this.eventSink = eventSink
    }

    override fun onCancel(arguments: Any?) {
        eventSink = null
//             messageChannel = null
    }

    private fun speakOut(textToSpeak: String) {
//        val text = editText!!.text.toString()
        Log.e("Speaking ", textToSpeak)
        tts!!.speak(textToSpeak, TextToSpeech.QUEUE_FLUSH, null, "")
    }

    fun createMethodChannel(): MethodChannel? {

        var backgroundMethodChannel: MethodChannel? = null;
        var engine: FlutterEngine? = null;
        if (getEngine() == null) {
            engine = FlutterEngine(this)
            // Define a DartEntrypoint
            val entrypoint: DartExecutor.DartEntrypoint =
                    DartExecutor.DartEntrypoint.createDefault()
            // Execute the DartEntrypoint within the FlutterEngine.
            engine.dartExecutor.executeDartEntrypoint(entrypoint)
        } else {
            engine = getEngine();
        }

        backgroundMethodChannel = MethodChannel(engine?.dartExecutor?.binaryMessenger, NOTIF_CHANNEL)
        return backgroundMethodChannel
    }

    fun getEngine(): FlutterEngine? {
        return FlutterEngineCache.getInstance().get(NOTIF_CHANNEL);
    }

    fun displayNotification(mqttMessage: String) {
        val mapper = ObjectMapper().registerKotlinModule()
//        Toast.makeText(this, "First Received a message :"+mqttMessage, Toast.LENGTH_LONG).show()
        try {
            mapper.disable(DeserializationFeature.FAIL_ON_UNKNOWN_PROPERTIES)
            val notificationContent: NotificationModel = mapper.readValue(mqttMessage)
//            Toast.makeText(this, "Second Received a message :"+notificationContent.content+"\t"+notificationContent.title, Toast.LENGTH_LONG).show()
            val notificationBuilder = NotificationCompat.Builder(this, "notification")
                    .setContentText(notificationContent.content)
                    .setContentTitle(notificationContent.title)
                    .setWhen(notificationContent.dateTime)
//                    .setSound(Uri.parse("android.resource://" + packageName + "/raw/notification_sound"))
                    .setSmallIcon(R.mipmap.app_icon)
                    .setVibrate(longArrayOf(100, 200, 300, 400, 500, 400, 300, 200, 400))
                    .build()
            try {
                speakOut(notificationContent.title + " " + notificationContent.content)
            } catch (ex: Exception) {
                Toast.makeText(this, ex.message, Toast.LENGTH_LONG).show()
            }
            manager.notify(System.currentTimeMillis().toInt(), notificationBuilder);
        } catch (ex: Exception) {
            Log.e("Json Deserialization", ex.message.toString())
            Toast.makeText(this, "Json Deserialization :" + ex.message.toString(), Toast.LENGTH_LONG).show()
        }
//        notificationBuilder
    }

    fun getMac(context: Context): String {
        val manager = context.getSystemService(Context.WIFI_SERVICE) as WifiManager
        val info = manager.connectionInfo
        return info.macAddress.toUpperCase()
    }

    private fun connectToMqtt() {

        val serverURI = "tcp://" + mqttURL + ":" + mqttPort;
        val topic = "stat/notification"
        //topicsToBeSubscribed.add("stat/wired/+/POWER")
        topicsToBeSubscribed.add(topic)
        Log.e("MAC Address", getMac(this))
        var connectionParams = MQTTConnectionParams("MQTTSample" + getMac(this), serverURI, topicsToBeSubscribed, "", "")
        mqttManager = MQTTmanager(connectionParams, this, { topic, message -> nativeToFlutter(topic, message) })
        mqttManager?.connect()
    }

    fun nativeToFlutter(topic: String, mqttMessage: String) {
        try {
            MethodChannel(MainActivity._flutterEngine!!.dartExecutor.binaryMessenger,
                    CHANNEL).invokeMethod("nativeToFlutter", mqttMessage)
        } catch (ex: Exception) {
            if (topic.contains("POWER")) {
                Log.e("MQTT", "Unsubscribing the topic " + "stat/wired/+/POWER")
                mqttManager?.unsubscribe("stat/wired/+/POWER")
                isWriredStatSubscribed = false
            }
        }
        try {
            if (topic.contains("notification"))
                displayNotification(mqttMessage)
            else {

                val mapper = ObjectMapper().registerKotlinModule()
                val genericModel: GenericModel = GenericModel();
                genericModel.topic = topic;
                genericModel.message = mqttMessage;
//                Log.e("Mqtt Message", mqttMessage)
                /*val applianceModel: ApplianceModel = ApplianceModel();
                applianceModel.message = mapper.writeValueAsString(genericModel)
                applianceModel.topic = topic*/

                eventSink?.success(mapper.writeValueAsString(genericModel))
            }
//            Log.e("Event", "Sending $mqttMessage")
        } catch (ex: Exception) {

        }

//        MethodChannel(MainActivity._flutterEngine!!.dartExecutor.binaryMessenger,
//                NOTIF_CHANNEL).invokeMethod("nativeToFlutter",mqttMessage)
    }

    override fun onMethodCall(call: MethodCall, result: MethodChannel.Result) {
        when (call.method) {
            //here lies the platform methods calls
        }
    }

    @RequiresApi(Build.VERSION_CODES.O)
    private fun createNotificationChannel(channelId: String, channelName: String): String {
        val audioAttributes: AudioAttributes = AudioAttributes.Builder()
                .setContentType(AudioAttributes.CONTENT_TYPE_SONIFICATION)
                .setUsage(AudioAttributes.USAGE_ALARM)
                .build()
        channel = NotificationChannel(channelId,
                channelName, NotificationManager.IMPORTANCE_HIGH)
        Log.e("TAG", channel.name.toString())
        channel.lightColor = Color.BLUE
        channel.enableLights(true)
        channel.enableVibration(true)

        channel.lockscreenVisibility = Notification.VISIBILITY_PRIVATE
//        channel.setSound(Uri.parse("android.resource://" + packageName + "/raw/notification_sound") , audioAttributes)
        manager = getSystemService(Context.NOTIFICATION_SERVICE) as NotificationManager
        manager.createNotificationChannel(channel)
        return channelId
    }

    private fun startForeground() {
        val channelId =
                if (Build.VERSION.SDK_INT >= Build.VERSION_CODES.O) {
                    createNotificationChannel("notification", "notification")
                } else {
                    // If earlier version channel ID is not used
                    // https://developer.android.com/reference/android/support/v4/app/NotificationCompat.Builder.html#NotificationCompat.Builder(android.content.Context)
                    ""
                }
        if (Build.VERSION.SDK_INT < Build.VERSION_CODES.O)
            manager = getSystemService(Context.NOTIFICATION_SERVICE) as NotificationManager
        builder = NotificationCompat.Builder(this, channelId)
        builder
                .setOngoing(true)
                .setOnlyAlertOnce(true)
                .setSmallIcon(R.mipmap.app_icon)
                .setContentTitle("Home Automation Service")
                .setVibrate(longArrayOf(100, 200, 300, 400, 500, 400, 300, 200, 400))
                .setContentText("Notification Serivce is running")
                .setCategory(Notification.CATEGORY_SERVICE)
        //connect(this)
        startForeground(1, builder.build())
    }

    private fun updateNotification(text: String) {
        builder
                .setContentText(text)
        manager.notify(notificationId, builder.build());
    }

    override fun onStartCommand(intent: Intent?, flags: Int, startId: Int): Int {

        startService()

        try {
            messageChannel = EventChannel(MainActivity._flutterEngine!!.dartExecutor.binaryMessenger, NOTIF_CHANNEL)
            messageChannel?.setStreamHandler(this)
        } catch (ex: Exception) {
        }
        if (mqttManager == null) {
            connectToMqtt()
        }

        Log.d("TAG", "On start command")
        return START_STICKY
    }


    override fun onBind(intent: Intent?): IBinder? {
        return null;
    }

    fun startService() {
    }

    @Deprecated("Not used anymore")
    fun connect(context: Context) {
        val serverURI = mqttURL + ":" + mqttPort
//        val serverURI = "tcp://" + mqttURL +":"+ mqttPort
        Log.e("MQTT", "Connecting to server " + serverURI)
        try {

            mqttClient = MqttAndroidClient(context, serverURI, MqttClient.generateClientId())
            // mqttClient.
            Log.e(TAG, "HERE1")
            mqttClient.setCallback(object : MqttCallback {
                override fun messageArrived(topic: String?, message: MqttMessage?) {
//                    Log.d(TAG, "Receive message: ${message.toString()} from topic: $topic")
                }

                override fun connectionLost(cause: Throwable?) {
                    Log.d(TAG, "Connection lost ${cause.toString()}")
                }

                override fun deliveryComplete(token: IMqttDeliveryToken?) {

                }
            })
            Log.e(TAG, "HERE2")
            val options = MqttConnectOptions()
            options.setSSLProperties(null)
            options.isAutomaticReconnect = SOLACE_CONNECTION_RECONNECT

            options.isCleanSession = SOLACE_CONNECTION_CLEAN_SESSION

            // options.userName = SOLACE_CLIENT_USER_NAME

            // options.password = SOLACE_CLIENT_PASSWORD.toCharArray()

            options.connectionTimeout = SOLACE_CONNECTION_TIMEOUT

            options.keepAliveInterval = SOLACE_CONNECTION_KEEP_ALIVE_INTERVAL

            // val context = this
            mqttClient.connect(options, null, object : IMqttActionListener {
                override fun onSuccess(asyncActionToken: IMqttToken?) {
                    Log.d(TAG, "Connection success")
                    subscribe("stat/notification", 2)
//                    Toast.makeText(context, "Connected to MQTT!", Toast.LENGTH_LONG).show()
                }

                override fun onFailure(asyncActionToken: IMqttToken?, exception: Throwable?) {
                    Log.e(TAG, "Connection failure")
                    Log.e(TAG, "Connection to " + serverURI + " failed!")
                    Toast.makeText(context, "Connection to MQTT failed!", Toast.LENGTH_LONG).show()
                }
            })
            //Toast.makeText(context, "Connected to MQTT!", Toast.LENGTH_LONG).show()
        } catch (e: MqttException) {
            Toast.makeText(context, "Connection to MQTT failed!", Toast.LENGTH_LONG).show()
            Log.e(TAG, "Connection to MQTT failed!")
            //mqttClient.reconnect()
            e.printStackTrace()
        }

    }

    fun subscribe(topic: String, qos: Int = 1) {
        try {

            mqttClient.subscribe(topic, qos, null, object : IMqttActionListener {
                override fun onSuccess(asyncActionToken: IMqttToken?) {
                    Log.e(TAG, "Subscribed to $topic")
                }

                override fun onFailure(asyncActionToken: IMqttToken?, exception: Throwable?) {
                    Log.e(TAG, "Failed to subscribe $topic")
                }
            })
        } catch (e: MqttException) {
            e.printStackTrace()
        }
    }


    fun publish(topic: String, msg: String, qos: Int = 1, retained: Boolean = false) {
        try {
            val message = MqttMessage()
            message.payload = msg.toByteArray(Charsets.UTF_8)
            message.qos = qos
            message.isRetained = retained
            mqttClient.publish(topic, message, null, object : IMqttActionListener {
                override fun onSuccess(asyncActionToken: IMqttToken?) {
                    Log.d(TAG, "$msg published to $topic")
                }

                override fun onFailure(asyncActionToken: IMqttToken?, exception: Throwable?) {
                    Log.d(TAG, "Failed to publish $msg to $topic")
                }
            })
        } catch (e: MqttException) {
            e.printStackTrace()
        }
    }

    fun disconnect() {
        try {
            mqttClient.disconnect(null, object : IMqttActionListener {
                override fun onSuccess(asyncActionToken: IMqttToken?) {
                    Log.d(TAG, "Disconnected")
                }

                override fun onFailure(asyncActionToken: IMqttToken?, exception: Throwable?) {
                    Log.d(TAG, "Failed to disconnect")
                }
            })
        } catch (e: MqttException) {
            e.printStackTrace()
        }
    }

    override fun onInit(status: Int) {
        if (status == TextToSpeech.SUCCESS) {
            // set US English as language for tts
            val result = tts!!.setLanguage(Locale.US)
            tts!!.setSpeechRate(0.9f)
            tts!!.setPitch(1.0f)
            if (result == TextToSpeech.LANG_MISSING_DATA || result == TextToSpeech.LANG_NOT_SUPPORTED) {
                Log.e("TTS", "The Language specified is not supported!")
            } /*else {
                buttonSpeak!!.isEnabled = true
            }*/

        } else {
            Log.e("TTS", "Initilization Failed!")
        }
    }
}