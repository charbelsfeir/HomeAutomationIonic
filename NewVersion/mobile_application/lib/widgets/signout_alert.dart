import 'package:flutter/material.dart';

class SignOutAlert {
  SignOutAlert({required this.context, required this.callbackFunction});
  Function callbackFunction;
  BuildContext context;
  showAlert() {
    showDialog<String>(
      context: context,
      barrierDismissible: false, // user must tap button!
      builder: (BuildContext context) {
        return AlertDialog(
          title: const Text('Sign Out'),
          content: const Text("Are you sure you want to sign out?"),
          actions: <Widget>[
            TextButton(
              child: const Text('No'),
              onPressed: () {
                Navigator.of(context).pop();
              },
            ),
            TextButton(
              child: const Text('Yes'),
              onPressed: () {
                callbackFunction(context);
                Navigator.of(context).pop();
              },
            ),
          ],
        );
      },
    );
  }
}
