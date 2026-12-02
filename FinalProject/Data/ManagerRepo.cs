namespace FinalProject.Data;

public static class ManagerRepo
{
    // ---------------- Helpers ----------------

    private static int Exec(string sql, params (string Name, object? Value)[] parameters)
    {
        using var conn = Db.Open();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = sql;
        foreach (var (name, value) in parameters)
            cmd.Parameters.AddWithValue(name, value ?? DBNull.Value);
        return cmd.ExecuteNonQuery();
    }

    private static long Count(string sql, params (string Name, object? Value)[] parameters)
    {
        using var conn = Db.Open();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = sql;
        foreach (var (name, value) in parameters)
            cmd.Parameters.AddWithValue(name, value ?? DBNull.Value);
        return Convert.ToInt64(cmd.ExecuteScalar());
    }

    // ---------------- Menu items ----------------

    public static void AddMenuItem(MenuItem m) => Exec(@"
        INSERT INTO MenuItems (Name, CategoryID, Description, Price, ImagePath, IsAvailable, IsActive)
        VALUES ($name, $cat, $desc, $price, $img, $avail, 1)",
        ("$name", m.Name), ("$cat", m.CategoryID), ("$desc", m.Description),
        ("$price", (double)m.Price), ("$img", m.ImagePath), ("$avail", m.IsAvailable ? 1 : 0));

    public static void UpdateMenuItem(MenuItem m) => Exec(@"
        UPDATE MenuItems
        SET Name = $name, CategoryID = $cat, Description = $desc, Price = $price,
            ImagePath = $img, IsAvailable = $avail
        WHERE ItemID = $id",
        ("$name", m.Name), ("$cat", m.CategoryID), ("$desc", m.Description),
        ("$price", (double)m.Price), ("$img", m.ImagePath), ("$avail", m.IsAvailable ? 1 : 0),
        ("$id", m.ItemID));

    public static void SetMenuItemActive(int itemId, bool active) =>
        Exec("UPDATE MenuItems SET IsActive = $a WHERE ItemID = $id", ("$a", active ? 1 : 0), ("$id", itemId));

    // ---------------- Users ----------------

    public static List<User> GetUsers(bool includeRemoved)
    {
        var list = new List<User>();
        using var conn = Db.Open();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = @"SELECT UserID, Username, FullName, Role, IsActive FROM Users " +
            (includeRemoved ? "" : "WHERE IsActive = 1 ") +
            @"ORDER BY CASE Role WHEN 'Manager' THEN 0 WHEN 'Server' THEN 1 ELSE 2 END, FullName";
        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            list.Add(new User
            {
                UserID = r.GetInt32(0),
                Username = r.GetString(1),
                FullName = r.GetString(2),
                Role = r.GetString(3),
                IsActive = r.GetInt32(4) == 1
            });
        }
        return list;
    }

    public static bool UsernameTaken(string username, int? exceptUserId) =>
        Count("SELECT COUNT(*) FROM Users WHERE Username = $u AND UserID <> $id",
              ("$u", username), ("$id", exceptUserId ?? -1)) > 0;

    public static void AddUser(User u, string password) => Exec(@"
        INSERT INTO Users (Username, PasswordHash, FullName, Role)
        VALUES ($u, $p, $name, $role)",
        ("$u", u.Username), ("$p", UserRepo.HashPassword(password)),
        ("$name", u.FullName), ("$role", u.Role));

    // newPassword = null keeps the current password
    public static void UpdateUser(User u, string? newPassword)
    {
        Exec("UPDATE Users SET Username = $u, FullName = $name, Role = $role WHERE UserID = $id",
             ("$u", u.Username), ("$name", u.FullName), ("$role", u.Role), ("$id", u.UserID));

        if (!string.IsNullOrEmpty(newPassword))
            Exec("UPDATE Users SET PasswordHash = $p WHERE UserID = $id",
                 ("$p", UserRepo.HashPassword(newPassword)), ("$id", u.UserID));
    }

    public static void SetUserActive(int userId, bool active) =>
        Exec("UPDATE Users SET IsActive = $a WHERE UserID = $id", ("$a", active ? 1 : 0), ("$id", userId));

    // ---------------- Tables ----------------

    public static List<DiningTable> GetTables(bool includeRemoved)
    {
        var list = new List<DiningTable>();
        using var conn = Db.Open();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT TableID, TableNumber, Seats, Status, IsActive FROM DiningTables " +
            (includeRemoved ? "" : "WHERE IsActive = 1 ") + "ORDER BY TableNumber";
        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            list.Add(new DiningTable
            {
                TableID = r.GetInt32(0),
                TableNumber = r.GetInt32(1),
                Seats = r.GetInt32(2),
                Status = r.GetString(3),
                IsActive = r.GetInt32(4) == 1
            });
        }
        return list;
    }

    public static bool TableNumberTaken(int number, int? exceptTableId) =>
        Count("SELECT COUNT(*) FROM DiningTables WHERE TableNumber = $n AND TableID <> $id",
              ("$n", number), ("$id", exceptTableId ?? -1)) > 0;

    public static int NextTableNumber() =>
        (int)Count("SELECT COALESCE(MAX(TableNumber), 0) + 1 FROM DiningTables");

    public static bool TableHasOpenOrder(int tableId) =>
        Count(@"SELECT COUNT(*) FROM Orders WHERE TableID = $id
                AND Status IN ('NotStarted', 'Preparing', 'Ready')", ("$id", tableId)) > 0;

    public static void AddTable(int number, int seats) =>
        Exec("INSERT INTO DiningTables (TableNumber, Seats, Status) VALUES ($n, $s, 'Available')",
             ("$n", number), ("$s", seats));

    public static void UpdateTable(int tableId, int number, int seats) =>
        Exec("UPDATE DiningTables SET TableNumber = $n, Seats = $s WHERE TableID = $id",
             ("$n", number), ("$s", seats), ("$id", tableId));

    public static void SetTableActive(int tableId, bool active) =>
        Exec("UPDATE DiningTables SET IsActive = $a, Status = 'Available' WHERE TableID = $id",
             ("$a", active ? 1 : 0), ("$id", tableId));
}