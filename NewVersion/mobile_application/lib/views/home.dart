import 'dart:convert';
import 'dart:io';
import 'dart:isolate';
import 'dart:typed_data';

import 'package:firebase_auth/firebase_auth.dart';
import 'package:flutter/cupertino.dart';
import 'package:flutter/foundation.dart';
import 'package:flutter/material.dart';
import 'package:flutter/services.dart';
import 'package:flutter_foreground_task/flutter_foreground_task.dart';
import 'package:flutter_local_notifications/flutter_local_notifications.dart';
import 'package:fluttertoast/fluttertoast.dart';
// import 'package:foreground_service/foreground_service.dart';
import 'package:google_fonts/google_fonts.dart';
import 'package:mobile_application/models/notification_model.dart';
import 'package:mobile_application/services/notification_service.dart';
import 'package:mobile_application/widgets/home_button.dart';
import 'package:mobile_application/widgets/signout_alert.dart';
import 'package:mqtt_client/mqtt_client.dart';
import 'package:rxdart/subjects.dart';
import '../utils/constants.dart';

FlutterLocalNotificationsPlugin flutterLocalNotificationsPlugin =
    FlutterLocalNotificationsPlugin();
// initialise the plugin. app_icon needs to be a added as a drawable resource to the Android head project
const AndroidInitializationSettings initializationSettingsAndroid =
    AndroidInitializationSettings('@mipmap/app_icon');
// final IOSInitializationSettings initializationSettingsIOS =
//     IOSInitializationSettings(
//         onDidReceiveLocalNotification: onDidReceiveLocalNotification);
final MacOSInitializationSettings initializationSettingsMacOS =
    MacOSInitializationSettings();
final InitializationSettings initializationSettings = InitializationSettings(
    android: initializationSettingsAndroid,
    // iOS: initializationSettingsIOS,
    macOS: initializationSettingsMacOS);

/// Streams are created so that app can respond to notification-related events
/// since the plugin is initialised in the `main` function
final BehaviorSubject<ReceivedNotification> didReceiveLocalNotificationSubject =
    BehaviorSubject<ReceivedNotification>();

final BehaviorSubject<String?> selectNotificationSubject =
    BehaviorSubject<String?>();

const MethodChannel platform =
    MethodChannel('dexterx.dev/flutter_local_notifications_example');
const AndroidNotificationChannel channel = AndroidNotificationChannel(
    'notification', // id
    'High Importance Notifications', // title
    description:
        'This channel is used for important notifications.', // description
    importance: Importance.high,
    playSound: true);

class ReceivedNotification {
  ReceivedNotification({
    required this.id,
    required this.title,
    required this.body,
    required this.payload,
  });

  final int id;
  final String? title;
  final String? body;
  final String? payload;
}

String? selectedNotificationPayload;

class HomePage extends StatefulWidget {
  @override
  State<StatefulWidget> createState() => _HomePageState();
}

class _HomePageState extends State<HomePage> {
  ReceivePort? _receivePort;
  static const platform = MethodChannel('notification');
  static const EventChannel _notificationChannel = EventChannel('notif_channel');

  void initializeMqtt() async {
    Constants.MQTT_CLIENT.onDisconnected = onDisconnected;
    Constants.MQTT_CLIENT.onConnected = onConnected;
    Constants.MQTT_CLIENT.onSubscribed = onSubscribed;
    final SecurityContext context = SecurityContext.defaultContext;
    final connMessage = MqttConnectMessage()
        .withWillRetain()
        .withClientIdentifier("mobile_client")
        .startClean()
        .withWillQos(MqttQos.exactlyOnce);
    Constants.MQTT_CLIENT.keepAlivePeriod = 60;
    Constants.MQTT_CLIENT.autoReconnect = true;
    Constants.MQTT_CLIENT.connectionMessage = connMessage;
    Constants.MQTT_CLIENT.secure = false;
    Constants.MQTT_CLIENT.onBadCertificate = (dynamic a) => false;
    Constants.MQTT_CLIENT.securityContext = context;
    try {
      await Constants.MQTT_CLIENT.connect();
      // print(Constants.MQTT_CLIENT.connectionStatus?.state.name);
      // Fluttertoast.showToast(
      //   msg: Constants.MQTT_CLIENT.connectionStatus == null
      //       ? "Not connected"
      //       : Constants.MQTT_CLIENT.connectionStatus!.state.name,
      //   backgroundColor: Colors.red.shade900,
      //   textColor: Colors.black,
      // );
      Constants.MQTT_CLIENT.updates
          ?.listen((List<MqttReceivedMessage<MqttMessage>> c) async {
        final MqttPublishMessage message = c[0].payload as MqttPublishMessage;
        // final payload =
        final payload =
            MqttPublishPayload.bytesToStringAsString(message.payload.message);
        // print(c[0].payload);
        print('Received message: $payload topic: ${c[0].topic}>');

      });
      // Constants.MQTT_CLIENT
      // .subscribe("stat/wired/0/POWER", MqttQos.atLeastOnce);
      Constants.MQTT_CLIENT.subscribe("stat/notification", MqttQos.atLeastOnce);
    } catch (e) {
      print('Exception: $e');
      // Fluttertoast.showToast(
      //   msg: e.toString(),
      //   backgroundColor: Colors.red.shade900,
      //   textColor: Colors.black,
      // );
    }
  }

  Future<dynamic> handlePlatformChannelMethods() async {
    print("Waiting service response");
    platform.setMethodCallHandler((methodCall) async {
      if (methodCall.method == "nativeToFlutter") {
        String mqttMessage = methodCall.arguments;
        // List<String> result = text.split(' ');
        // String user = result[0];
        // String message = result[1];

        // print(message);
      }
    });
        }

        _displayNotification(message)
        {
          print(message);
          NotificationModel notificationModel =
          NotificationModel.fromMqtt(jsonDecode(message));
          _showInsistentNotification(notificationModel.title,
              notificationModel.content, notificationModel.alertLevel.toString());
        }

  Future<void> _startService() async {
    try {
      final result = await platform.invokeMethod('startExampleService');
      print("Resule $result");

      handlePlatformChannelMethods();
      // setState(() {
      // _serverState = result;
      // });
    } on PlatformException catch (e) {
      print("Failed to invoke method: '${e.message}'.");
    }
    _notificationChannel.receiveBroadcastStream().listen((message) {
      _displayNotification(message);
    });
    /*StreamBuilder<String>(stream: _notificationChannel.receiveBroadcastStream().cast(),builder: (BuildContext context, AsyncSnapshot<String> snapshot) {
      if(snapshot.hasData)
      {
        print("got data");
        _displayNotification(snapshot.data);
      }
      return Container();
    });*/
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
    }
  }

  void onConnected() {
    print(
        'EXAMPLE::OnConnected client callback - Client connection was successful');
    // Fluttertoast.showToast(
    //   msg: "MQTT Client connected",
    // );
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

  // Future<void> _configureLocalTimeZone() async {
  //   if (kIsWeb || Platform.isLinux) {
  //     return;
  //   }
  //   tz.initializeTimeZones();
  //   final String? timeZoneName = await FlutterNativeTimezone.getLocalTimezone();
  //   tz.setLocalLocation(tz.getLocation(timeZoneName!));
  // }

  Future<void> _showInsistentNotification(
      String title, String body, String payload) async {
    // This value is from: https://developer.android.com/reference/android/app/Notification.html#FLAG_INSISTENT
    const int insistentFlag = 4;
    final AndroidNotificationDetails androidPlatformChannelSpecifics =
        AndroidNotificationDetails('notification', 'notification',
            channelDescription: 'your channel description',
            importance: Importance.max,
            priority: Priority.high,
            ticker: 'ticker',
            playSound: true,
            additionalFlags: Int32List.fromList(<int>[insistentFlag]));
    final NotificationDetails platformChannelSpecifics =
        NotificationDetails(android: androidPlatformChannelSpecifics);
    await flutterLocalNotificationsPlugin
        .show(0, title, body, platformChannelSpecifics, payload: payload);
    // Fluttertoast.showToast(
    //   msg: "Showing Notification",
    //   backgroundColor: Colors.red.shade900,
    //   textColor: Colors.black,
    // );
  }

  void selectNotification(String? payload) async {
    if (payload != null) {
      debugPrint('notification payload: $payload');
    }
    await Navigator.push(
      context,
      MaterialPageRoute<void>(builder: (context) => HomePage()),
    );
  }

  Future<void> _initializeNotification() async {
    // await _configureLocalTimeZone();
    await flutterLocalNotificationsPlugin.initialize(initializationSettings,
        onSelectNotification: selectNotification);
    final NotificationAppLaunchDetails? notificationAppLaunchDetails =
        !kIsWeb && Platform.isLinux
            ? null
            : await flutterLocalNotificationsPlugin
                .getNotificationAppLaunchDetails();
    String initialRoute = "/";
    if (notificationAppLaunchDetails?.didNotificationLaunchApp ?? false) {
      selectedNotificationPayload = notificationAppLaunchDetails!.payload;
      initialRoute = "/home";
    }

    const AndroidInitializationSettings initializationSettingsAndroid =
        AndroidInitializationSettings('@mipmap/app_icon');
  }

  void _requestPermissions() {
    flutterLocalNotificationsPlugin
        .resolvePlatformSpecificImplementation<
            IOSFlutterLocalNotificationsPlugin>()
        ?.requestPermissions(
          alert: true,
          badge: true,
          sound: true,
        );
    flutterLocalNotificationsPlugin
        .resolvePlatformSpecificImplementation<
            MacOSFlutterLocalNotificationsPlugin>()
        ?.requestPermissions(
          alert: true,
          badge: true,
          sound: true,
        );
  }

  void _configureDidReceiveLocalNotificationSubject() {
    didReceiveLocalNotificationSubject.stream
        .listen((ReceivedNotification receivedNotification) async {
      await showDialog(
        context: context,
        builder: (BuildContext context) => CupertinoAlertDialog(
          title: receivedNotification.title != null
              ? Text(receivedNotification.title!)
              : null,
          content: receivedNotification.body != null
              ? Text(receivedNotification.body!)
              : null,
          actions: <Widget>[
            CupertinoDialogAction(
              isDefaultAction: true,
              onPressed: () async {
                Navigator.of(context, rootNavigator: true).pop();
                await Navigator.push(
                  context,
                  MaterialPageRoute<void>(builder: (BuildContext context) {
                    print(receivedNotification.payload);
                    HomePage();
                    return Container();
                  }
                      // SecondPage(receivedNotification.payload),
                      ),
                );
              },
              child: const Text('Ok'),
            )
          ],
        ),
      );
    });
  }

  void _configureSelectNotificationSubject() {
    selectNotificationSubject.stream.listen((String? payload) async {
      await Navigator.pushNamed(context, '/secondPage');
    });
  }

  @override
  void dispose() {
    // didReceiveLocalNotificationSubject.close();
    // selectNotificationSubject.close();
    super.dispose();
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

  Future<bool> _startForegroundTask() async {
    // You can save data using the saveData function.
    await FlutterForegroundTask.saveData(key: 'customData', value: 'hello');
    // await FlutterForegroundTask.updateService(
    //     notificationText: "Text", notificationTitle: "Test");
    ReceivePort? receivePort;
    if (await FlutterForegroundTask.isRunningService) {
      receivePort = await FlutterForegroundTask.restartService();
    } else {
      receivePort = await FlutterForegroundTask.startService(
        notificationTitle: 'Home Automation',
        notificationText: 'Tap to return to the app',
        callback: startCallback,
      );
      FlutterForegroundTask.setTaskHandler(NotificationService());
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
    // _initForegroundTask();
    // _startForegroundTask();
    _initializeNotification();
    _requestPermissions();
    _configureDidReceiveLocalNotificationSubject();
    _configureSelectNotificationSubject();
    // initializeMqtt();
    // Fluttertoast.showToast(
    //   msg: "Home page",
    // );
    _startService();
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
