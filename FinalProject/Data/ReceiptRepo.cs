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
        return receipt;
    }

    // the last served order on a table (used by the Receipt button)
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