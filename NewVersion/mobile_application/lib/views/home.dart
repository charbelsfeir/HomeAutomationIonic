import 'package:firebase_auth/firebase_auth.dart';
import 'package:flutter/foundation.dart';
import 'package:flutter/material.dart';
import 'package:google_fonts/google_fonts.dart';
import 'package:mobile_application/widgets/home_button.dart';
import 'package:mobile_application/widgets/signout_alert.dart';

class HomePage extends StatelessWidget {
  const HomePage({Key? key}) : super(key: key);

  void goToControlPage() {
    if (kDebugMode) {
      print("Control page");
    }
  }

  void goToSettingPage() {
    if (kDebugMode) {
      print("Setting page");
    }
  }

  void _signOut(BuildContext context) async {
    if (kDebugMode) {
      print("Signing out");
    }
    await FirebaseAuth.instance.signOut();
    Navigator.of(context).pushNamed('/signin');
  }

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      body: Column(
        children: [
          Flexible(
            flex: 1,
            // fit: FlexFit.loose,
            child: Container(
              padding: const EdgeInsets.all(20),
              child: GestureDetector(
                onTap: () {
                  if (kDebugMode) {
                    print("Signout button pressed");
                  }
                  SignOutAlert(context: context, callbackFunction: _signOut)
                      .showAlert();
                },
                child: const Icon(
                  IconData(
                    0xe3b3,
                    fontFamily: 'MaterialIcons',
                  ),
                  size: 40,
                ),
              ),
              alignment: Alignment.topRight,
            ),
          ),
          Flexible(
            flex: 4,
            child: Container(
              child: Column(
                mainAxisAlignment: MainAxisAlignment.spaceEvenly,
                children: [
                  HomeButton(
                      textContent: "Control",
                      callbackFunction: goToControlPage),
                  HomeButton(
                      textContent: "Settings",
                      callbackFunction: goToSettingPage),
                  // TextButton(onPressed: ()=>{}, child: Text("H"))
                ],
              ),
              alignment: Alignment.center,
            ),
          ),
        ],
      ),
      backgroundColor: Colors.amber.shade500,
    );
  }
}
