using System.Globalization;

namespace FinalProject.Data;

// numbers for the top cards
public class DashboardSummary
{
    public decimal SalesToday { get; set; }
    public int OrdersToday { get; set; }
    public int OpenOrders { get; set; }
    public decimal SalesYesterday { get; set; }

    public decimal AverageOrder => OrdersToday == 0 ? 0 : SalesToday / OrdersToday;
}

// sales for one day (used for the line chart)
public class DayTotal
{
    public DateTime Day { get; set; }
    public decimal Total { get; set; }
    public int Orders { get; set; }
}

// one row in top items
public class ItemSales
{
    public string Name { get; set; } = "";
    public int Quantity { get; set; }
    public decimal Revenue { get; set; }
}

// one completed order in sales history
public class SaleRow
{
    public int OrderID { get; set; }
    public DateTime OrderDate { get; set; }
    public int TableNumber { get; set; }
    public string ServerName { get; set; } = "";
    public int Items { get; set; }
    public decimal Subtotal { get; set; }
    public decimal Tax { get; set; }
    public decimal Total { get; set; }
}

// all the queries for the manager dashboard and sales history
// only Completed orders count as sales
public static class DashboardRepo
{
    private static string D(DateTime d) => d.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
    private static decimal Money(double v) => Math.Round((decimal)v, 2);

    public static DashboardSummary GetSummary()
    {
        using var conn = Db.Open();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = @"
            SELECT
              (SELECT COALESCE(SUM(Total), 0) FROM Orders WHERE Status = 'Completed' AND date(OrderDate) = $today),
              (SELECT COUNT(*) FROM Orders WHERE Status = 'Completed' AND date(OrderDate) = $today),
              (SELECT COUNT(*) FROM Orders WHERE Status IN ('NotStarted', 'Preparing', 'Ready')),
              (SELECT COALESCE(SUM(Total), 0) FROM Orders WHERE Status = 'Completed' AND date(OrderDate) = $yesterday)";
        cmd.Parameters.AddWithValue("$today", D(DateTime.Today));
        cmd.Parameters.AddWithValue("$yesterday", D(DateTime.Today.AddDays(-1)));

        using var r = cmd.ExecuteReader();
        r.Read();
        return new DashboardSummary
        {
            SalesToday = Money(r.GetDouble(0)),
            OrdersToday = r.GetInt32(1),
            OpenOrders = r.GetInt32(2),
            SalesYesterday = Money(r.GetDouble(3))
        };
    }

    // sales per day for the last X days, days with no sales are 0
    public static List<DayTotal> GetDailyTotals(int days)
    {
        DateTime from = DateTime.Today.AddDays(-(days - 1));
        var found = new Dictionary<string, DayTotal>();

        using (var conn = Db.Open())
        using (var cmd = conn.CreateCommand())
        {
            cmd.CommandText = @"
                SELECT date(OrderDate), COALESCE(SUM(Total), 0), COUNT(*)
                FROM Orders
                WHERE Status = 'Completed' AND date(OrderDate) BETWEEN $from AND $to
                GROUP BY date(OrderDate)";
            cmd.Parameters.AddWithValue("$from", D(from));
            cmd.Parameters.AddWithValue("$to", D(DateTime.Today));

            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                found[r.GetString(0)] = new DayTotal
                {
                    Total = Money(r.GetDouble(1)),
                    Orders = r.GetInt32(2)
                };
            }
        }

        var list = new List<DayTotal>();
        for (int i = 0; i < days; i++)
        {
            DateTime day = from.AddDays(i);
            found.TryGetValue(D(day), out DayTotal? t);
            list.Add(new DayTotal { Day = day, Total = t?.Total ?? 0, Orders = t?.Orders ?? 0 });
        }
        return list;
    }

    // how many tables are Available / Occupied / Reserved
    public static Dictionary<string, int> GetTableStatusCounts()
    {
        var counts = new Dictionary<string, int> { ["Available"] = 0, ["Occupied"] = 0, ["Reserved"] = 0 };

        using var conn = Db.Open();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT Status, COUNT(*) FROM DiningTables WHERE IsActive = 1 GROUP BY Status";
        using var r = cmd.ExecuteReader();
        while (r.Read())
            counts[r.GetString(0)] = r.GetInt32(1);

        return counts;
    }

    // best selling items by money made
    public static List<ItemSales> GetTopItems(DateTime from, DateTime to, int top)
    {
        var list = new List<ItemSales>();

        using var conn = Db.Open();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = @"
            SELECT m.Name, SUM(oi.Quantity), SUM(oi.Quantity * oi.UnitPrice)
            FROM OrderItems oi
            JOIN Orders o ON o.OrderID = oi.OrderID
            JOIN MenuItems m ON m.ItemID = oi.ItemID
            WHERE o.Status = 'Completed' AND date(o.OrderDate) BETWEEN $from AND $to
            GROUP BY m.ItemID, m.Name
            ORDER BY 3 DESC
            LIMIT $top";
        cmd.Parameters.AddWithValue("$from", D(from));
        cmd.Parameters.AddWithValue("$to", D(to));
        cmd.Parameters.AddWithValue("$top", top);

        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            list.Add(new ItemSales
            {
                Name = r.GetString(0),
                Quantity = r.GetInt32(1),
                Revenue = Money(r.GetDouble(2))
            });
        }
        return list;
    }

    // completed orders between two dates (newest first)
    public static List<SaleRow> GetSales(DateTime from, DateTime to)
    {
        var list = new List<SaleRow>();

        using var conn = Db.Open();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = @"
            SELECT o.OrderID, o.OrderDate, t.TableNumber, u.FullName,
                   (SELECT COALESCE(SUM(Quantity), 0) FROM OrderItems WHERE OrderID = o.OrderID),
                   o.Subtotal, o.TaxAmount, o.Total
            FROM Orders o
            JOIN DiningTables t ON t.TableID = o.TableID
            JOIN Users u ON u.UserID = o.UserID
            WHERE o.Status = 'Completed' AND date(o.OrderDate) BETWEEN $from AND $to
            ORDER BY o.OrderDate DESC";
        cmd.Parameters.AddWithValue("$from", D(from));
        cmd.Parameters.AddWithValue("$to", D(to));

        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            list.Add(new SaleRow
            {
                OrderID = r.GetInt32(0),
                OrderDate = DateTime.Parse(r.GetString(1), CultureInfo.InvariantCulture),
                TableNumber = r.GetInt32(2),
                ServerName = r.GetString(3),
                Items = r.GetInt32(4),
                Subtotal = Money(r.GetDouble(5)),
                Tax = Money(r.GetDouble(6)),
                Total = Money(r.GetDouble(7))
            });
        }
        return list;
    }
}
