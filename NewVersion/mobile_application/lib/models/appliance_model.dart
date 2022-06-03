import 'package:mobile_application/models/alarm_model.dart';
import 'package:mobile_application/models/timer_model.dart';

class ApplianceModel {
  final bool state;
  final int id;
  final String name;
  final TimerModel timer;
  final AlaramModel alarm;

  ApplianceModel({
    required this.name,
    required this.id,
    required this.state,
    required this.alarm,
    required this.timer,
  });

  ApplianceModel.fromMqtt(Map<String, dynamic> mqttApplianceMqp)
      : name = mqttApplianceMqp['name'],
        id = mqttApplianceMqp['id'],
        timer = TimerModel.fromMqtt(mqttApplianceMqp['timer']),
        alarm = AlaramModel.fromMqtt(mqttApplianceMqp['alarm']),
        state = mqttApplianceMqp['state'];
}
