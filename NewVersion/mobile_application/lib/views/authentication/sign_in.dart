import 'package:flutter/material.dart';
import 'package:google_fonts/google_fonts.dart';
import 'package:mobile_application/services/authentication_service.dart';
import 'package:mobile_application/services/user_service.dart';
import 'package:mobile_application/utils/constants.dart';
import 'package:mobile_application/views/authentication/sign_up.dart';

import '../../models/user_model.dart';
import '../home.dart';

class SignIn extends StatefulWidget {
  @override
  State<StatefulWidget> createState() => _SignInState();
}

class _SignInState extends State<SignIn> {
  bool isLoading = false;
  final formKey = GlobalKey<FormState>();
  final UserService _userService = UserService();
  final AuthenticationService _authenticationService = AuthenticationService();
  TextEditingController emailController = TextEditingController();
  TextEditingController passwordController = TextEditingController();
  signIn() async {
    if (formKey.currentState!.validate()) {
      setState(() {
        isLoading = true;
      });
      var result = await _authenticationService.SignInWithEmailAndPassword(
          UserModel.fromEmailAndPassword(
        emailController.text.trim().toLowerCase(),
        passwordController.text.trim(),
      ));
      // print(result);
      if (result == null) {
        setState(() {
          isLoading = false;
        });
      } else {
        // var userLoggedIn =
        //     // await firebaseUserService.getUserByEmail(emailController.text);
        _userService.saveUserLoginDataInSharedPreferences(UserModel.forLogin(
          emailController.text,
          passwordController.text,
          true,
          true,
        ));
        Navigator.pushReplacement(
          context,
          MaterialPageRoute(
            builder: (context) => const HomePage(),
          ),
        );
      }
    }
  }

  resetPassword() {
    _authenticationService.ResetPassword(UserModel.fromEmailAndPassword(
        emailController.text, passwordController.text));
  }

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      // appBar: MainAppBar(context),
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
                child: Stack(children: [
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
                                  controller: emailController,
                                  validator: (value) {
                                    return value == null ||
                                            value.isEmpty ||
                                            value.length < 6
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
                                  controller: passwordController,
                                  validator: (value) {
                                    return value == null ||
                                            value.isEmpty ||
                                            value.length < 6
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
                                )
                              ],
                            ),
                          ),
                          const SizedBox(
                            height: 20,
                          ),
                          GestureDetector(
                            onTap: () {
                              resetPassword();
                            },
                            child: Container(
                              alignment: Alignment.centerRight,
                              child: const Text(
                                "Forgot Password ?",
                                textAlign: TextAlign.start,
                              ),
                            ),
                          ),
                          const SizedBox(
                            height: 10,
                          ),
                          GestureDetector(
                            onTap: () {
                              signIn();
                            },
                            child: Container(
                              width: MediaQuery.of(context).size.width,
                              alignment: Alignment.center,
                              padding: const EdgeInsets.symmetric(vertical: 20),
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
                                "Sign In",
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
                          /*Container(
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
                              "Sign In With Google",
                              textAlign: TextAlign.center,
                              style: TextStyle(
                                color: Colors.blue.shade300,
                                fontSize: 18.0,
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
                                const Text("Don't have an account? "),
                                GestureDetector(
                                  onTap: () {
                                    Navigator.pushReplacement(
                                        context,
                                        MaterialPageRoute(
                                            builder: (context) => SignUp()));
                                  },
                                  child: const Text(
                                    "Register Now",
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
                ]),
              ),
            ),
    );
  }
}
