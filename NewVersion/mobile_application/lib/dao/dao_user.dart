import 'package:mobile_application/models/user_model.dart';
import 'package:shared_preferences/shared_preferences.dart';

class DaoUser {
  // _sharedPreferences = SharedPreferences.getInstance();
  static SharedPreferences? _sharedPreferences;

  static createInstance() async {
    _sharedPreferences = await SharedPreferences.getInstance();
  }

  static Future<bool?> getUserIsLoggedInSharedPreferences() async {
    if (_sharedPreferences == null) {
      _sharedPreferences = await SharedPreferences.getInstance();
    }
    return _sharedPreferences?.getBool("isLoggedIn");
  }

  static void saveUserIsLoggedInSharedPreferences(bool status) async {
    await _sharedPreferences?.setBool('isLoggedIn', status);
  }

  static String? getUserEmailFromSharedPreferences() {
    return _sharedPreferences?.getString("email");
  }

  static void saveEmailInSharedPreferences(String email) async {
    await _sharedPreferences?.setString("email", email);
  }

  static String? getUserUsernameFromSharedPreferences() {
    return _sharedPreferences?.getString("username");
  }

  static void saveUsernameInSharedPreferences(String username) async {
    await _sharedPreferences?.setString("username", username);
  }

  static String? getUserPasswordFromSharedPreferences() {
    return _sharedPreferences?.getString("password");
  }

  static void savePasswordSharedPreferences(String password) async {
    await _sharedPreferences?.setString("password", password);
  }

  static String? getUserIdFromSharedPreferences() {
    return _sharedPreferences?.getString("userId");
  }

  static void saveUserIdSharedPreferences(String userId) async {
    await _sharedPreferences?.setString("userId", userId);
  }

  static bool getUserSignedUpSharedPreferences() {
    return _sharedPreferences?.getBool("isSignedUp") ?? false;
  }

  static void saveUserSignedUpSharedPreferences(bool isSignedUp) async {
    await _sharedPreferences?.setBool("isSignedUp", isSignedUp);
  }

  static String? getDocIdSharedPreferences() {
    return _sharedPreferences?.getString("docId");
  }

  static void saveDocIdSharedPreferences(String docId) async {
    await _sharedPreferences?.setString("docId", docId);
  }
}
