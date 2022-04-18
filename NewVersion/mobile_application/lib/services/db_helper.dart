import 'package:path/path.dart';
import 'package:sqflite/sqflite.dart';

import '../utils/user_contract.dart';

class DbHelper {
  DbHelper._();

  static final DbHelper db = DbHelper._();

  static Database? _db; // = initDb();

  static Future<Database?> get database async {
    // _db = await initDb();
    if (_db == null || !_db!.isOpen) {
      _db = await initDb();
      print(_db);
    }
    return _db;
  }

  static initDb() async {
    print("Initializing DB");
    String documentsDirectory = await getDatabasesPath();
    String path = join(documentsDirectory, "homeautomation.db");
    var theDb = await openDatabase(path,
        version: 1, onCreate: _onCreate, onUpgrade: _onUpgrade);
    print(theDb);
    return theDb;
  }

  static void _onCreate(Database db, int version) async {
    await db.execute(UserContract.SQL_CREATE_TABLE);
    // await db.execute(ChatRecordContract.SQL_CREATE_TABLE);
    // await db.execute(ChatroomContract.SQL_CREATE_TABLE);
    // await db.execute(UserChatroomContract.SQL_CREATE_TABLE);
  }

  static void _onUpgrade(Database db, int oldVersion, int newVersion) async {
    print("Upgrading database from $oldVersion to $newVersion");
    await _clearDatabase(db);
    _onCreate(db, newVersion);
  }

  static Future<void> _clearDatabase(Database db) async {
    await db.execute(UserContract.SQL_DELETE_TABLE);
    // await db.execute(ChatRecordContract.SQL_DELETE_TABLE);
    // await db.execute(ChatRecordContract.SQL_DELETE_TABLE);
    // await db.execute(UserChatroomContract.SQL_DELETE_TABLE);
  }

  static Future<void> deleteDatabase() async {
    String documentsDirectory = await getDatabasesPath();
    databaseFactory
        .deleteDatabase(join(documentsDirectory, "homeautomation.db"));
  }
}
