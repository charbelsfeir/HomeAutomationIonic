import 'dart:io';
import 'dart:isolate';

import 'package:firebase_auth/firebase_auth.dart';
import 'package:flutter/foundation.dart';
import 'package:flutter/material.dart';
import 'package:flutter_foreground_task/flutter_foreground_task.dart';
import 'package:fluttertoast/fluttertoast.dart';
// import 'package:foreground_service/foreground_service.dart';
import 'package:google_fonts/google_fonts.dart';
import 'package:mobile_application/services/notification_service.dart';
import 'package:mobile_application/widgets/home_button.dart';
import 'package:mobile_application/widgets/signout_alert.dart';
import 'package:mqtt_client/mqtt_client.dart';

import '../utils/constants.dart';

class HomePage extends StatefulWidget {
  @override
  State<StatefulWidget> createState() => _HomePageState();
}

class _HomePageState extends State<HomePage> {
  ReceivePort? _receivePort;

  void initializeMqtt() async {
    Constants.MQTT_CLIENT.onDisconnected = onDisconnected;

    /// Add the successful connection callback
    Constants.MQTT_CLIENT.onConnected = onConnected;

    /// Add a subscribed callback, there is also an unsubscribed callback if you need it.
    /// You can add these before connection or change them dynamically after connection if
    /// you wish. There is also an onSubscribeFail callback for failed subscriptions, these
    /// can fail either because you have tried to subscribe to an invalid topic or the broker
    /// rejects the subscribe request.
    Constants.MQTT_CLIENT.onSubscribed = onSubscribed;
    // Constants.MQTT_CLIENT.onBadCertificate = onBadCertificate;
    final SecurityContext context = SecurityContext.defaultContext;
    final connMessage = MqttConnectMessage()
        .withClientIdentifier("mobile_client")
        // .authenticateAs('username', 'password')
        // .keepAliveFor(60)
        // .withWillTopic('willtopic')
        // .withWillMessage('Will message')
        .startClean()
        .withWillQos(MqttQos.atLeastOnce);
    // Constants.MQTT_CLIENT.setProtocolV311();
    // context.setAlpnProtocols(["SSLv3"], false);
    Constants.MQTT_CLIENT.keepAlivePeriod = 60;
    Constants.MQTT_CLIENT.autoReconnect = true;
    Constants.MQTT_CLIENT.connectionMessage = connMessage;
    Constants.MQTT_CLIENT.secure = false;
    Constants.MQTT_CLIENT.onBadCertificate = (dynamic a) => false;
    Constants.MQTT_CLIENT.securityContext = context;
    try {
      await Constants.MQTT_CLIENT.connect();

      Constants.MQTT_CLIENT.updates
          ?.listen((List<MqttReceivedMessage<MqttMessage>> c) {
        final MqttPublishMessage message = c[0].payload as MqttPublishMessage;
        // final payload =
        final payload =
            MqttPublishPayload.bytesToStringAsString(message.payload.message);
        // print(c[0].payload);
        print('Received message: $payload topic: ${c[0].topic}>');
      });
      Constants.MQTT_CLIENT.subscribe("stat/notification", MqttQos.atLeastOnce);
    } catch (e) {
      print('Exception: $e');
      Fluttertoast.showToast(
        msg: e.toString(),
        backgroundColor: Colors.red.shade900,
        textColor: Colors.black,
      );
    }
  }

  void onSubscribed(String topic) {
    print('EXAMPLE::Subscription confirmed for topic $topic');
  }

  /// The unsolicited disconnect callback
  void onDisconnected() {
    print('EXAMPLE::OnDisconnected client callback - Client disconnection');
    if (Constants.MQTT_CLIENT.connectionStatus!.disconnectionOrigin ==
        MqttDisconnectionOrigin.solicited) {
      print('EXAMPLE::OnDisconnected callback is solicited, this is correct');
    } else {
      print(
          'EXAMPLE::OnDisconnected callback is unsolicited or none, this is incorrect - exiting');
      // exit(-1);
    }
    // if (pongCount == 3) {
    //   print('EXAMPLE:: Pong count is correct');
    // } else {
    //   print('EXAMPLE:: Pong count is incorrect, expected 3. actual $pongCount');
    // }
  }

  /// The successful connect callback
  void onConnected() {
    print(
        'EXAMPLE::OnConnected client callback - Client connection was successful');
    Fluttertoast.showToast(
      msg: "MQTT Client connected",
    );
  }

  void goToControlPage() {
    if (kDebugMode) {
      print("Control page");
    }
  }

  void goToSettingPage() {
    if (kDebugMode) {
      print("Setting page");
    }
  }

  void _signOut(BuildContext context) async {
    if (kDebugMode) {
      print("Signing out");
    }
    await FirebaseAuth.instance.signOut();
    Navigator.of(context).pushNamed('/signin');
  }

  void startCallback() {
    // The setTaskHandler function must be called to handle the task in the background.
    if (kDebugMode) {
      print("Starting service");
    }
    FlutterForegroundTask.setTaskHandler(NotificationService());
  }

  Future<void> _initForegroundTask() async {
    await FlutterForegroundTask.init(
      androidNotificationOptions: AndroidNotificationOptions(
        channelId: 'notification_channel_id',
        channelName: 'Foreground Notification',
        channelDescription:
            'This notification appears when the foreground service is running.',
        channelImportance: NotificationChannelImportance.HIGH,
        priority: NotificationPriority.HIGH,
        iconData: const NotificationIconData(
          resType: ResourceType.mipmap,
          resPrefix: ResourcePrefix.ic,
          name: 'launcher',
        ),
        // buttons: [
        //   const NotificationButton(id: 'sendButton', text: 'Send'),
        //   const NotificationButton(id: 'testButton', text: 'Test'),
        // ],
      ),
      iosNotificationOptions: const IOSNotificationOptions(
        showNotification: true,
        playSound: false,
      ),
      foregroundTaskOptions: const ForegroundTaskOptions(
        interval: 5000,
        autoRunOnBoot: true,
        allowWifiLock: true,
      ),
      printDevLog: true,
    );
  }

  /*void foregroundServiceFunction() {
    debugPrint("The current time is: ${DateTime.now()}");
    ForegroundService.notification.setText("The time was: ${DateTime.now()}");

    if (!ForegroundService.isIsolateCommunicationSetup) {
      ForegroundService.setupIsolateCommunication((data) {
        debugPrint("bg isolate received: $data");
      });
    }

    ForegroundService.sendToPort("message from bg isolate");
  }

  void maybeStartFGS() async {
    ///if the app was killed+relaunched, this function will be executed again
    ///but if the foreground service stayed alive,
    ///this does not need to be re-done
    if (!(await ForegroundService.foregroundServiceIsStarted())) {
      await ForegroundService.setServiceIntervalSeconds(5);

      //necessity of editMode is dubious (see function comments)
      await ForegroundService.notification.startEditMode();

      await ForegroundService.notification
          .setTitle("Example Title: ${DateTime.now()}");
      await ForegroundService.notification
          .setText("Example Text: ${DateTime.now()}");

      await ForegroundService.notification.finishEditMode();

      await ForegroundService.startForegroundService(foregroundServiceFunction);
      await ForegroundService.getWakeLock();
    }

    ///this exists solely in the main app/isolate,
    ///so needs to be redone after every app kill+relaunch
    await ForegroundService.setupIsolateCommunication((data) {
      debugPrint("main received: $data");
    });
  }*/

  Future<bool> _startForegroundTask() async {
    // You can save data using the saveData function.
    await FlutterForegroundTask.saveData(key: 'customData', value: 'hello');

    ReceivePort? receivePort;
    if (await FlutterForegroundTask.isRunningService) {
      receivePort = await FlutterForegroundTask.restartService();
    } else {
      receivePort = await FlutterForegroundTask.startService(
        notificationTitle: 'Home Automation',
        notificationText: 'Tap to return to the app',
        callback: startCallback,
      );
    }

    if (receivePort != null) {
      _receivePort = receivePort;
      _receivePort?.listen((message) {
        if (message is DateTime) {
          print('receive timestamp: $message');
        } else if (message is int) {
          print('receive updateCount: $message');
        }
      });

      return true;
    }

    return false;
  }

  Future<bool> _stopForegroundTask() async {
    return await FlutterForegroundTask.stopService();
  }

  /*startForegroundService() async {
    final fgsIsRunning = await ForegroundService.foregroundServiceIsStarted();
    String appMessage;

    if (fgsIsRunning) {
      await ForegroundService.stopForegroundService();
      appMessage = "Stopped foreground service.";
    } else {
      maybeStartFGS();
      appMessage = "Started foreground service.";
    }
  }*/

  @override
  void initState() {
    super.initState();
    _initForegroundTask();
    _startForegroundTask();

    initializeMqtt();
    Fluttertoast.showToast(
      msg: "Home page",
    );
    // startForegroundService();
  }

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      body: Column(
        children: [
          Flexible(
            flex: 1,
            // fit: FlexFit.loose,
            child: Container(
              padding: const EdgeInsets.all(20),
              child: GestureDetector(
                onTap: () {
                  if (kDebugMode) {
                    print("Signout button pressed");
                  }
                  SignOutAlert(context: context, callbackFunction: _signOut)
                      .showAlert();
                },
                child: const Icon(
                  IconData(
                    0xe3b3,
                    fontFamily: 'MaterialIcons',
                  ),
                  size: 40,
                ),
              ),
              alignment: Alignment.topRight,
            ),
          ),
          Flexible(
            flex: 4,
            child: Container(
              child: Column(
                mainAxisAlignment: MainAxisAlignment.spaceEvenly,
                children: [
                  HomeButton(
                      textContent: "Control",
                      callbackFunction: goToControlPage),
                  HomeButton(
                      textContent: "Settings",
                      callbackFunction: goToSettingPage),
                  // TextButton(onPressed: ()=>{}, child: Text("H"))
                ],
              ),
              alignment: Alignment.center,
            ),
          ),
        ],
      ),
      backgroundColor: Colors.amber.shade500,
    );
  }
}
