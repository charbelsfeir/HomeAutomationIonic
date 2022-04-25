import 'dart:async';
import 'dart:io';
import 'dart:isolate';

import 'package:flutter/foundation.dart';
import 'package:flutter/material.dart';
import 'package:flutter_foreground_task/flutter_foreground_task.dart';
import 'package:fluttertoast/fluttertoast.dart';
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
    initializeMqtt();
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

  void initializeMqtt() async {
    Constants.MQTT_CLIENT.onDisconnected = onDisconnected;
    Constants.MQTT_CLIENT.onConnected = onConnected;
    Constants.MQTT_CLIENT.onSubscribed = onSubscribed;
    final SecurityContext context = SecurityContext.defaultContext;
    final connMessage = MqttConnectMessage()
        .withClientIdentifier("mobile_client")
        .startClean()
        .withWillQos(MqttQos.atLeastOnce);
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
    }
  }

  void onConnected() {
    print(
        'EXAMPLE::OnConnected client callback - Client connection was successful');
    Fluttertoast.showToast(
      msg: "MQTT Client connected",
    );
  }
}
