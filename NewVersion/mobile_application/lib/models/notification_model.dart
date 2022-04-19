import 'dart:convert';

class NotificationModel {
  final String title;
  final String content;
  final int alertLevel;

  NotificationModel(
      {required this.title, required this.content, required this.alertLevel});

  NotificationModel.fromMqtt(Map<String, dynamic> notificationMap)
      : title = notificationMap['title'],
        content = notificationMap['content'],
        alertLevel = notificationMap['alertLevel'];
}
