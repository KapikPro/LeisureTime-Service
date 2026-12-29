using Android.Content;
using Android.Database.Sqlite;

namespace LeisureTime_Service.Data;

internal sealed class LeisureTimeDatabase(Context context)
    : SQLiteOpenHelper(context, "leisure-time.db", null, 1)
{
    public override void OnConfigure(SQLiteDatabase? db)
    {
        ArgumentNullException.ThrowIfNull(db);
        base.OnConfigure(db);
        db.SetForeignKeyConstraintsEnabled(true);
    }

    public override void OnCreate(SQLiteDatabase? db)
    {
        ArgumentNullException.ThrowIfNull(db);
        db.ExecSQL("""
            CREATE TABLE ActivityType (
                ID INTEGER PRIMARY KEY AUTOINCREMENT,
                Name TEXT NOT NULL,
                Description TEXT,
                Active INTEGER NOT NULL DEFAULT 1 CHECK (Active IN (0, 1))
            )
            """);

        db.ExecSQL("""
            CREATE TABLE TimeRecord (
                ID INTEGER PRIMARY KEY AUTOINCREMENT,
                LeisureTime INTEGER NOT NULL REFERENCES ActivityType(ID) ON DELETE RESTRICT,
                Time_1 TEXT NOT NULL,
                Time_2 TEXT NOT NULL,
                Description TEXT,
                Active INTEGER NOT NULL DEFAULT 1 CHECK (Active IN (0, 1))
            )
            """);

        db.ExecSQL("CREATE INDEX IX_TimeRecord_LeisureTime ON TimeRecord(LeisureTime)");
    }

    public override void OnUpgrade(SQLiteDatabase? db, int oldVersion, int newVersion)
    {
        throw new NotSupportedException($"No database migration from version {oldVersion} to {newVersion}.");
    }
}
