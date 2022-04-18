import 'package:mobile_application/dao/dao_user.dart';

import '../models/user_model.dart';

class UserService {
  static Future<UserModel> getUserDataFromSharedPreferences() async {
    UserModel userModel = UserModel(
      isLoggedIn: await DaoUser.getUserIsLoggedInSharedPreferences() ?? false,
      email: DaoUser.getUserEmailFromSharedPreferences() ?? "",
      password: DaoUser.getUserPasswordFromSharedPreferences() ?? "",
      userId: DaoUser.getUserIdFromSharedPreferences() ?? "",
      isSignedUp: DaoUser.getUserSignedUpSharedPreferences(),
      username: DaoUser.getUserUsernameFromSharedPreferences() ?? "",
      // lastTimeAppUpdated: DaoUser.getLastTimeAppUpdated(),
    );
    // Constants.userModel = userModel;
    return userModel;
  }

  void saveUserLoginDataInSharedPreferences(UserModel userModel) {
    DaoUser.saveEmailInSharedPreferences(userModel.email);
    DaoUser.savePasswordSharedPreferences(userModel.password);
    DaoUser.saveUserIsLoggedInSharedPreferences(userModel.isLoggedIn);
    DaoUser.saveUserSignedUpSharedPreferences(userModel.isSignedUp);
  }

  void saveUserDataInSharedPrefrences(UserModel userModel) {
    DaoUser.saveEmailInSharedPreferences(userModel.email);
    DaoUser.savePasswordSharedPreferences(userModel.password);
    DaoUser.saveUsernameInSharedPreferences(userModel.username);
    DaoUser.saveUserIdSharedPreferences(userModel.userId);
    DaoUser.saveUserIsLoggedInSharedPreferences(userModel.isLoggedIn);
    DaoUser.saveUserSignedUpSharedPreferences(userModel.isSignedUp);
    // firebaseUserService.uploadUserInfo(
    //   new FirebaseUserModel(
    //     email: userModel.email,
    //     username: userModel.username,
    //     isLoggedIn: true,
    //   ),
    // );
  }

  void saveLogoutInSharedPreferences() async {
    DaoUser.saveUserIsLoggedInSharedPreferences(false);
    DaoUser.saveUserSignedUpSharedPreferences(true);
    // UserModel userModel = await getUserDataFromSharedPreferences();
    // Constants.userModel = null;
    // firebaseUserService.updateUserStatus(
    //   userModel,
    //   new FirebaseUserModel(
    //     email: userModel.email,
    //     isLoggedIn: false,
    //     username: userModel.username,
    //   ),
    // );
  }

  void saveLoginInSharedPreferences() async {
    DaoUser.saveUserIsLoggedInSharedPreferences(true);
    // DaoUser.saveUserSignedUpSharedPreferences(false);
  }
}
