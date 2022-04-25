import 'package:mqtt_client/mqtt_server_client.dart';

import '../models/user_model.dart';

class Constants {
  static late UserModel LOGGED_IN_USER;
  static String MQTT_SERVER = "charbelsfeir-33204.portmap.io";
  static final MQTT_CLIENT = MqttServerClient.withPort(
      //"10.188.10.227", "mobile_client", 1883,
      "charbelsfeir-33204.portmap.io",
      "mobile_client",
      33204,
      maxConnectionAttempts: 5);
  // static final MQTT_CLIENT = MqttServerClient.withPort(
  //     "192.168.16.170", "mobile_client", 1883,
  //     maxConnectionAttempts: 5);
}
