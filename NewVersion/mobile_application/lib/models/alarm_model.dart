class AlaramModel {
  final bool status;
  final DateTime starttime;
  final DateTime endtime;
  final bool startstatus;
  final bool endstatus;

  AlaramModel({
    required this.status,
    required this.starttime,
    required this.endtime,
    required this.startstatus,
    required this.endstatus,
  });

  AlaramModel.fromMqtt(Map<String, dynamic> mqttTimerMap)
      : status = mqttTimerMap['status'],
        startstatus = mqttTimerMap['startstatus'],
        endstatus = mqttTimerMap['endstatus'],
        starttime = DateTime.parse(
            (mqttTimerMap['starttime'] as String).replaceFirst("T", " ")),
        endtime = DateTime.parse(
            (mqttTimerMap['endtime'] as String).replaceFirst("T", " "));
}
