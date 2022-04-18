import 'package:mqtt_client/mqtt_server_client.dart';

import '../models/user_model.dart';

class Constants {
  static late UserModel LOGGED_IN_USER;
  static String MQTT_SERVER = "";
  static final client = MqttServerClient(MQTT_SERVER, '');
}
