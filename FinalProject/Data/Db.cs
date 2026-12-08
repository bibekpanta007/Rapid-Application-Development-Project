using Microsoft.Data.Sqlite;

namespace FinalProject.Data;

public static class Db
{
    // the database lives in the user's AppData folder (safe place for app data),
    // e.g. C:\Users\bibek\AppData\Local\Servora\restaurant.db
    private static readonly string DataDir = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Servora");

    private static readonly string DbPath = Path.Combine(DataDir, "restaurant.db");

    public static string ConnectionString => $"Data Source={DbPath};Foreign Keys=True";

    // shows where the database is (handy for the settings screen or debugging)
    public static string FilePath => DbPath;

    // Opens a connection; always use it with "using" so it closes automatically
    public static SqliteConnection Open()
    {
        var conn = new SqliteConnection(ConnectionString);
        conn.Open();
        return conn;
    }

    // Creates the database the first time the app runs
    public static void Initialize()
    {
        Directory.CreateDirectory(DataDir);   // make the Servora folder if it's not there yet
        if (File.Exists(DbPath)) return;
        RunScript("schema.sql");
        RunScript("seed.sql");
    }

    // Runs a .sql file from the Database folder (the .sql files still ship with the app)
    public static void RunScript(string fileName)
    {
        string path = Path.Combine(AppContext.BaseDirectory, "Database", fileName);
        string sql = File.ReadAllText(path);

        using var conn = Open();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = sql;
        cmd.ExecuteNonQuery();
    }

    // Puts the sample data back.
    // We don't delete the file, because other windows of the app may have it open.
    // schema.sql drops and creates all the tables again, then seed.sql fills them.
    public static void Reset()
    {
        RunScript("schema.sql");
        RunScript("seed.sql");
    }
}