class UserModel {
  String userId = "";
  String email = "";
  String password = "";
  String username = "";
  // final String docId;
  bool isLoggedIn = false;
  bool isSignedUp = false;
  UserModel({
    required this.userId,
    required this.email,
    required this.username,
    required this.password,
    // required this.docId,
    required this.isLoggedIn,
    required this.isSignedUp,
  });

  UserModel.fromUserId(this.userId);

  UserModel.fromEmailAndPassword(this.email, this.password);

  UserModel.forLogin(
      this.email, this.password, this.isLoggedIn, this.isSignedUp);
}
