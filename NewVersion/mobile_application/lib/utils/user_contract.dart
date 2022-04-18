class UserContract {
  UserContract();

  static const String TABLE_NAME = "user";
  static const String ID = "id";
  static const String USERNAME = "username";
  static const String EMAIL = "email";

  static const String SQL_CREATE_TABLE =
      "CREATE TABLE IF NOT EXISTS $TABLE_NAME ($ID INTEGER PRIMARY KEY AUTOINCREMENT, $USERNAME TEXT NOT NULL UNIQUE, $EMAIL TEXT NOT NULL UNIQUE)";

  static const String SQL_DELETE_TABLE = "DROP TABLE IF EXISTS $TABLE_NAME";
}
