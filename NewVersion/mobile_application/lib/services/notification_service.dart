import 'dart:async';
import 'dart:isolate';

import 'package:flutter/foundation.dart';
import 'package:flutter_foreground_task/flutter_foreground_task.dart';
// import 'package:geolocator/geolocator.dart';
import 'package:mobile_application/utils/constants.dart';
import 'package:mqtt_client/mqtt_client.dart';

class NotificationService extends TaskHandler {
  // StreamSubscription<Position>? streamSubscription;

  @override
  Future<void> onDestroy(DateTime timestamp) async {
    if (kDebugMode) {
      print("Destroyed");
    }
  }

  void callbackFunction() {
    if (kDebugMode) {
      print("here");
    }
  }

  @override
  Future<void> onEvent(DateTime timestamp, SendPort? sendPort) async {
    if (kDebugMode) {
      print("On event");
    }
    FlutterForegroundTask.updateService(
        notificationTitle: 'NotificationService',
        notificationText: timestamp.toString(),
        callback: callbackFunction);
  }

  @override
  void onButtonPressed(String id) {
    // Called when the notification button on the Android platform is pressed.
    print('onButtonPressed >> $id');
  }

  @override
  Future<void> onStart(DateTime timestamp, SendPort? sendPort) async {
    final customData =
        await FlutterForegroundTask.getData<String>(key: 'customData');
    if (kDebugMode) {
      print('customData: $customData');
    }
    // Constants.MQTT_CLIENT.onDisconnected = onDisconnected;

    // /// Add the successful connection callback
    // Constants.MQTT_CLIENT.onConnected = onConnected;

    // /// Add a subscribed callback, there is also an unsubscribed callback if you need it.
    // /// You can add these before connection or change them dynamically after connection if
    // /// you wish. There is also an onSubscribeFail callback for failed subscriptions, these
    // /// can fail either because you have tried to subscribe to an invalid topic or the broker
    // /// rejects the subscribe request.
    // Constants.MQTT_CLIENT.onSubscribed = onSubscribed;
    // Constants.MQTT_CLIENT.connect();
  }
}
