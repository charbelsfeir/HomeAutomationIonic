import 'package:firebase_auth/firebase_auth.dart';
import 'package:mobile_application/services/user_service.dart';

import '../models/user_model.dart';

class AuthenticationService {
  final FirebaseAuth _auth = FirebaseAuth.instance;
  final UserService _userService = UserService();

  UserModel? getUserFromFirebase(User? user) {
    return user != null ? UserModel.fromUserId(user.uid) : null;
  }

  Future SignInWithEmailAndPassword(UserModel userModel) async {
    try {
      UserCredential userCredential = await _auth.signInWithEmailAndPassword(
          email: userModel.email, password: userModel.password);
      User? user = userCredential.user;
      return getUserFromFirebase(user);
    } catch (e) {
      return null;
    }
  }

  Future SignUpWithEmailAndPassword(UserModel userModel) async {
    try {
      UserCredential userCredential =
          await _auth.createUserWithEmailAndPassword(
              email: userModel.email, password: userModel.password);
      User? user = userCredential.user;
      return getUserFromFirebase(user);
    } catch (e) {
      return e;
    }
  }

  Future ResetPassword(UserModel userModel) async {
    try {
      return await _auth.sendPasswordResetEmail(email: userModel.email);
    } catch (e) {
      print(e.toString());
    }
  }

  Future<void> SignOut() async {
    try {
      _userService.saveLogoutInSharedPreferences();
      return await _auth.signOut();
    } catch (e) {
      print(e.toString());
    }
  }
}
