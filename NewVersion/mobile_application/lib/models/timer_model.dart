import 'package:intl/intl.dart';

class TimerModel {
  final bool status;
  final String timeMode;
  final int time;
  final bool onoff;
  final DateTime starttime;
  final DateTime endtime;

  TimerModel({
    required this.status,
    required this.timeMode,
    required this.time,
    required this.onoff,
    required this.starttime,
    required this.endtime,
  });

  TimerModel.fromMqtt(Map<String, dynamic> mqttTimerMap)
      : status = mqttTimerMap['status'],
        time = mqttTimerMap['time'],
        timeMode = mqttTimerMap['timeMode'],
        onoff = mqttTimerMap['onoff'],
        starttime = DateTime.parse(
            (mqttTimerMap['starttime'] as String).replaceFirst("T", " ")),
        endtime = DateTime.parse(
            (mqttTimerMap['endtime'] as String).replaceFirst("T", " "));
}
