using System.Globalization;

namespace FinalProject.Data;

// everything we need to show one receipt
public class Receipt
{
    public int OrderID { get; set; }
    public DateTime OrderDate { get; set; }
    public int TableNumber { get; set; }
    public string ServerName { get; set; } = "";
    public decimal Subtotal { get; set; }
    public decimal TaxRate { get; set; }
    public decimal TaxAmount { get; set; }
    public decimal Total { get; set; }
    public List<OrderLine> Lines { get; } = new();

    // a table can order more than once (food, then dessert), so one bill can have many orders
    public List<int> OrderIDs { get; } = new();
    public bool MixedTax { get; set; }   // true if the orders had different tax rates
}

public static class ReceiptRepo
{
    // gets one order with its items, or null if it doesn't exist
    public static Receipt? Get(int orderId)
    {
        Receipt receipt;

        using (var conn = Db.Open())
        using (var cmd = conn.CreateCommand())
        {
            cmd.CommandText = @"
                SELECT o.OrderID, o.OrderDate, t.TableNumber, u.FullName,
                       o.Subtotal, o.TaxRate, o.TaxAmount, o.Total
                FROM Orders o
                JOIN DiningTables t ON t.TableID = o.TableID
                JOIN Users u ON u.UserID = o.UserID
                WHERE o.OrderID = $id";
            cmd.Parameters.AddWithValue("$id", orderId);

            using var r = cmd.ExecuteReader();
            if (!r.Read()) return null;

            receipt = new Receipt
            {
                OrderID = r.GetInt32(0),
                OrderDate = DateTime.Parse(r.GetString(1), CultureInfo.InvariantCulture),
                TableNumber = r.GetInt32(2),
                ServerName = r.GetString(3),
                Subtotal = Math.Round((decimal)r.GetDouble(4), 2),
                TaxRate = (decimal)r.GetDouble(5),
                TaxAmount = Math.Round((decimal)r.GetDouble(6), 2),
                Total = Math.Round((decimal)r.GetDouble(7), 2)
            };
        }

        // the items (we already wrote this in OrderRepo)
        receipt.Lines.AddRange(OrderRepo.GetLines(orderId));
        receipt.OrderIDs.Add(receipt.OrderID);
        return receipt;
    }

    // the full bill for the guests at a table right now:
    // every served order since they sat down, put together on one receipt
    public static Receipt? GetTableBill(int tableId)
    {
        var ids = new List<int>();

        using (var conn = Db.Open())
        using (var cmd = conn.CreateCommand())
        {
            cmd.CommandText = @"
                SELECT o.OrderID
                FROM Orders o
                JOIN DiningTables t ON t.TableID = o.TableID
                WHERE o.TableID = $id
                  AND o.Status = 'Completed'
                  AND t.OccupiedSince IS NOT NULL
                  AND o.OrderDate >= t.OccupiedSince
                ORDER BY o.OrderDate";
            cmd.Parameters.AddWithValue("$id", tableId);

            using var r = cmd.ExecuteReader();
            while (r.Read())
                ids.Add(r.GetInt32(0));
        }

        // nothing found (old data), just show the last served order
        if (ids.Count == 0)
        {
            int? last = LastServedOrder(tableId);
            return last == null ? null : Get(last.Value);
        }

        // first order is the base, then add the others to it
        Receipt? bill = Get(ids[0]);
        if (bill == null) return null;

        foreach (int id in ids.Skip(1))
        {
            Receipt? next = Get(id);
            if (next == null) continue;

            bill.OrderIDs.Add(next.OrderID);
            bill.Lines.AddRange(next.Lines);
            bill.Subtotal += next.Subtotal;
            bill.TaxAmount += next.TaxAmount;
            bill.Total += next.Total;
            if (next.TaxRate != bill.TaxRate) bill.MixedTax = true;
        }

        // same item ordered twice -> one line with the total quantity
        var merged = bill.Lines
            .GroupBy(l => new { l.Name, l.UnitPrice })
            .Select(g => new OrderLine { Name = g.Key.Name, UnitPrice = g.Key.UnitPrice, Quantity = g.Sum(l => l.Quantity) })
            .ToList();
        bill.Lines.Clear();
        bill.Lines.AddRange(merged);

        return bill;
    }

    // the last served order on a table (used when there is no sit-down time)
    public static int? LastServedOrder(int tableId)
    {
        using var conn = Db.Open();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = @"SELECT OrderID FROM Orders
                            WHERE TableID = $id AND Status = 'Completed'
                            ORDER BY CompletedAt DESC, OrderID DESC
                            LIMIT 1";
        cmd.Parameters.AddWithValue("$id", tableId);

        object? result = cmd.ExecuteScalar();
        return result == null ? null : Convert.ToInt32(result);
    }
}