import 'package:firebase_auth/firebase_auth.dart';
import 'package:flutter/cupertino.dart';
import 'package:flutter/material.dart';
import 'package:google_fonts/google_fonts.dart';
import 'package:mobile_application/services/authentication_service.dart';
import 'package:mobile_application/services/user_service.dart';
import 'package:mobile_application/views/authentication/sign_in.dart';

import '../../models/user_model.dart';

class SignUp extends StatefulWidget {
  @override
  State<StatefulWidget> createState() => _SignUp();
}

class _SignUp extends State<SignUp> {
  TextEditingController emailTextController = TextEditingController();
  TextEditingController usernameTextController = TextEditingController();
  TextEditingController passwordTextController = TextEditingController();
  final AuthenticationService _authenticationService = AuthenticationService();
  final UserService _userService = UserService();
  bool isLoading = false;
  String errorText = "";
  final formKey = GlobalKey<FormState>();

  void signUp() async {
    if (formKey.currentState!.validate()) {
      setState(() {
        isLoading = true;
      });
      var result = await _authenticationService.SignUpWithEmailAndPassword(
          UserModel.fromEmailAndPassword(
        emailTextController.text.trim().toLowerCase(),
        passwordTextController.text.trim(),
      ));
      if (result.runtimeType == FirebaseAuthException) {
        setState(() {
          errorText = result.toString();
          isLoading = false;
        });
      } else if (result != null) {
        _userService.saveUserDataInSharedPrefrences(
          UserModel(
              email: emailTextController.text,
              password: passwordTextController.text,
              userId: result.userId,
              username: usernameTextController.text,
              isLoggedIn: false,
              isSignedUp: true),
        );
        Navigator.pushReplacement(
            context, MaterialPageRoute(builder: (context) => SignIn()));
      } else {
        setState(() {
          isLoading = false;
        });
      }
    }
  }

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      backgroundColor: Colors.amber.shade500,
      body: isLoading
          ? Container(
              alignment: Alignment.center,
              child: const CircularProgressIndicator(),
            )
          : Container(
              height: MediaQuery.of(context).size.height - 50,
              alignment: Alignment.bottomCenter,
              child: SingleChildScrollView(
                reverse: false,
                child: Stack(
                  children: [
                    Positioned(
                      child: Container(
                        padding: const EdgeInsets.symmetric(horizontal: 24),
                        alignment: Alignment.bottomCenter,
                        child: Column(
                          mainAxisAlignment: MainAxisAlignment.end,
                          mainAxisSize: MainAxisSize.min,
                          children: [
                            Form(
                              key: formKey,
                              child: Column(
                                children: [
                                  TextFormField(
                                    style: GoogleFonts.mcLaren(
                                      fontStyle: FontStyle.normal,
                                      fontSize: 20,
                                      fontWeight: FontWeight.bold,
                                    ),
                                    controller: emailTextController,
                                    validator: (value) {
                                      return value == null ||
                                              value.isEmpty ||
                                              value.length < 5
                                          ? "Invalid Email"
                                          : null;
                                    },
                                    decoration: const InputDecoration(
                                        border: UnderlineInputBorder(),
                                        hintText: "Email",
                                        hintStyle: TextStyle(
                                          color: Colors.white,
                                          fontSize: 20,
                                        )),
                                  ),
                                  TextFormField(
                                    style: GoogleFonts.mcLaren(
                                      fontStyle: FontStyle.normal,
                                      fontSize: 20,
                                      fontWeight: FontWeight.bold,
                                    ),
                                    controller: usernameTextController,
                                    validator: (value) {
                                      return value == null ||
                                              value.isEmpty ||
                                              value.length < 5
                                          ? "Invalid Username"
                                          : null;
                                    },
                                    decoration: const InputDecoration(
                                        border: UnderlineInputBorder(),
                                        hintText: "Username",
                                        hintStyle: TextStyle(
                                          color: Colors.white,
                                          fontSize: 20,
                                        )),
                                  ),
                                  TextFormField(
                                    style: GoogleFonts.mcLaren(
                                      fontStyle: FontStyle.normal,
                                      fontSize: 20,
                                      fontWeight: FontWeight.bold,
                                    ),
                                    controller: passwordTextController,
                                    validator: (value) {
                                      // print(value.length);
                                      return value == null ||
                                              value.isEmpty ||
                                              value.length < 8
                                          ? "Invalid Password"
                                          : null;
                                    },
                                    obscureText: true,
                                    decoration: const InputDecoration(
                                      border: UnderlineInputBorder(),
                                      hintStyle: TextStyle(
                                        color: Colors.white,
                                        fontSize: 20,
                                      ),
                                      hintText: "Password",
                                    ),
                                  ),
                                ],
                              ),
                            ),
                            Text(
                              errorText,
                              style: GoogleFonts.mcLaren(
                                fontStyle: FontStyle.normal,
                                fontWeight: FontWeight.bold,
                                color: Colors.red.shade900,
                              ),
                            ),
                            const SizedBox(
                              height: 20,
                            ),
                            GestureDetector(
                              onTap: () {
                                signUp();
                                print("Sign Up pressed");
                              },
                              child: Container(
                                width: MediaQuery.of(context).size.width,
                                alignment: Alignment.center,
                                padding:
                                    const EdgeInsets.symmetric(vertical: 20),
                                decoration: BoxDecoration(
                                  borderRadius: BorderRadius.circular(30),
                                  gradient: LinearGradient(
                                    colors: [
                                      Colors.amber.shade700,
                                      Colors.amber.shade900,
                                    ],
                                  ),
                                ),
                                child: const Text(
                                  "Sign Up",
                                  textAlign: TextAlign.center,
                                  style: TextStyle(
                                    color: Colors.white54,
                                    fontSize: 18.0,
                                  ),
                                ),
                              ),
                            ),
                            const SizedBox(
                              height: 10,
                            ),
                            /*GestureDetector(
                              onTap: () {
                                print("Sign Up With google pressed");
                              },
                              child: Container(
                                width: MediaQuery.of(context).size.width,
                                alignment: Alignment.center,
                                padding: EdgeInsets.symmetric(vertical: 20),
                                decoration: BoxDecoration(
                                  borderRadius: BorderRadius.circular(30),
                                  gradient: LinearGradient(
                                    colors: [
                                      Colors.white60,
                                      Colors.white70,
                                    ],
                                  ),
                                ),
                                child: Text(
                                  "Sign Up With Google",
                                  textAlign: TextAlign.center,
                                  style: TextStyle(
                                    color: Colors.blue.shade300,
                                    fontSize: 18.0,
                                  ),
                                ),
                              ),
                            ),
                            SizedBox(
                              height: 10,
                            ),*/
                            Container(
                              alignment: Alignment.center,
                              child: Row(
                                mainAxisAlignment: MainAxisAlignment.center,
                                children: [
                                  const Text("Already have an account? "),
                                  GestureDetector(
                                    onTap: () {
                                      Navigator.pushReplacement(
                                          context,
                                          MaterialPageRoute(
                                              builder: (context) => SignIn()));
                                    },
                                    child: const Text(
                                      "Sign in now",
                                      style: TextStyle(
                                        decoration: TextDecoration.underline,
                                      ),
                                    ),
                                  ),
                                ],
                              ),
                            ),
                            const SizedBox(
                              height: 10,
                            ),
                          ],
                        ),
                      ),
                    ),
                  ],
                ),
              ),
            ),
    );
  }
}
