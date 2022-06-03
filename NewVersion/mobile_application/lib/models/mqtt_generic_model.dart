import 'package:mqtt_client/mqtt_client.dart';

class MqttGenericModel {
  final String topic;
  final String message;

  MqttGenericModel({required this.topic, required this.message});

  MqttGenericModel.fromMqtt(Map<String, dynamic> mqttGenericMap)
      : topic = mqttGenericMap['topic'],
        message = mqttGenericMap['message'];
}
