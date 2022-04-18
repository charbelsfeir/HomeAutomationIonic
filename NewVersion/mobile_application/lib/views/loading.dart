import 'package:firebase_auth/firebase_auth.dart';
import 'package:firebase_core/firebase_core.dart';
import 'package:flutter/cupertino.dart';
import 'package:flutter/material.dart';
import 'package:google_fonts/google_fonts.dart';
import 'package:mobile_application/models/user_model.dart';
import 'package:mobile_application/services/user_service.dart';
import 'package:mobile_application/utils/constants.dart';
import 'package:mobile_application/views/authentication/sign_in.dart';
import 'package:mobile_application/views/authentication/sign_up.dart';
import 'package:mobile_application/views/home.dart';
import 'package:percent_indicator/linear_percent_indicator.dart';

import '../services/db_helper.dart';

class LoadingPage extends StatefulWidget {
  const LoadingPage({Key? key}) : super(key: key);

  @override
  State<StatefulWidget> createState() => _LoadingPageState();
}

class _LoadingPageState extends State<LoadingPage> {
  late UserModel _userModel;
  late bool loading;
  String loadingState = "Loading...";
  double loadingPercent = 0.0;
  Future<void> getUserSettings() async {
    // await AppRepository.resetLastTimeAppUpdated();
    // if (!isUpdateRequired) {

    _userModel = await UserService.getUserDataFromSharedPreferences();
    setState(() {
      loadingState = "Authentication check...";
      loading = false;
      loadingPercent = 0.5;
    });
    User? firebaseUser = FirebaseAuth.instance.currentUser;
    if (firebaseUser != null && firebaseUser.email == _userModel.email) {
      _userModel.isLoggedIn = true;
    } else {
      _userModel.isLoggedIn = false;
    }
    setState(() {
      loadingState = "Everything is ready";
      loading = false;
      loadingPercent = 1.0;
    });
    Constants.LOGGED_IN_USER = _userModel;
    await navigateToTheAppropriatePage();
  }

  Future<void> initializeDatabases() async {
    try {
      setState(() {
        loadingState = "Connecting to firebase...";
        loadingPercent = 0.1;
      });
      await Firebase.initializeApp();
      print(Firebase.apps);
    } on Exception catch (_) {
      await Firebase.initializeApp();
    }
    setState(() {
      loadingState = "Fetching local DB...";
      loadingPercent = 0.4;
    });
    await DbHelper.database;
  }

  initializeApplication() async {
    await initializeDatabases();
    await getUserSettings();
  }

  Future<void> navigateToTheAppropriatePage() async {
    Navigator.pushReplacement(
        context,
        MaterialPageRoute(
          fullscreenDialog: true,
          builder: (context) => _userModel.isLoggedIn == true
              ? const HomePage()
              : _userModel.isSignedUp
                  ? SignIn()
                  : SignUp(),
        ));
  }

  @override
  void initState() {
    // getApplicationVersion();
    initializeApplication();
    super.initState();
  }

  @override
  Widget build(BuildContext context) {
    return MaterialApp(
      title: 'Home Automation',
      theme: ThemeData(
        primarySwatch: Colors.amber,
      ),
      home: Scaffold(
        backgroundColor: Colors.amber.shade500,
        body: Container(
          alignment: Alignment.bottomCenter,
          // mainAxisAlignment: MainAxisAlignment.center,
          child: Column(
            mainAxisAlignment: MainAxisAlignment.center,
            children: [
              Flexible(
                flex: 2,
                fit: FlexFit.tight,
                child: Container(
                  // flex: 2,
                  alignment: Alignment.bottomCenter,
                  child: Text(
                    "Home Automation",
                    style: GoogleFonts.mcLaren(
                      fontStyle: FontStyle.italic,
                      fontSize: 34.0,
                      fontWeight: FontWeight.bold,
                    ),
                  ),
                ),
              ),
              Flexible(
                flex: 2,
                fit: FlexFit.tight,
                // alignment: Alignment.bottomCenter,
                // flex: 1,
                child: Container(
                  padding: const EdgeInsets.only(
                    bottom: 5,
                  ),
                  child: Column(
                    mainAxisAlignment: MainAxisAlignment.end,
                    children: [
                      Text(
                        loadingState,
                        style: GoogleFonts.mcLaren(
                          fontStyle: FontStyle.normal,
                          fontSize: 16.0,
                          fontWeight: FontWeight.bold,
                        ),
                      ),
                      // const SizedBox(
                      //   height: 50,
                      // ),
                      LinearPercentIndicator(
                        width: MediaQuery.of(context).size.width,
                        animation: true,
                        backgroundColor: Colors.white,
                        fillColor: Colors.amber.shade700,
                        percent: loadingPercent,
                        animationDuration: 4000,
                        linearGradient: LinearGradient(colors: [
                          Colors.amber.shade600,
                          Colors.amber.shade900,
                        ]),
                        onAnimationEnd: () {
                          navigateToTheAppropriatePage();
                          // Navigator.pushReplacement(
                          //     context,
                          //     MaterialPageRoute(
                          //       builder: (context) =>
                          //           _userModel.isLoggedIn == true
                          //               ? HomePage()
                          //               : SignUp(),
                          //     ));
                        },
                      ),
                    ],
                  ),
                ),
              ),
            ],
          ),

          // )
          // ],
        ),
      ),
    );
  }
}
