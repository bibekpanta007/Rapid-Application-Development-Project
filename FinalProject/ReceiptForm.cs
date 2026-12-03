using System.Text;
using FinalProject.Data;
using FinalProject.UI;

namespace FinalProject;

public partial class ReceiptForm : Form
{
    // how many characters fit on one receipt line
    private const int LineWidth = 44;

    public ReceiptForm(int orderId)
    {
        InitializeComponent();
        if (Theme.AppIcon != null) Icon = Theme.AppIcon;
        Theme.StyleButton(btnClose, ButtonKind.Secondary);
        btnClose.Click += (s, e) => Close();

        lblRestaurant.Text = Theme.RestaurantName;
        lblPowered.Text = "Powered by " + Theme.AppName;

        Receipt? receipt;
        try
        {
            receipt = ReceiptRepo.Get(orderId);
        }
        catch (Exception ex)
        {
            lblInfo.Text = "Could not load receipt: " + ex.Message;
            return;
        }

        if (receipt == null)
        {
            lblInfo.Text = "Order not found.";
            return;
        }

        ShowReceipt(receipt);
    }

    private void ShowReceipt(Receipt r)
    {
        Text = $"Receipt - Order #{r.OrderID}";
        string line = new string('-', LineWidth);

        // top part: order, table, server, date
        lblInfo.Text =
            Row($"Order #{r.OrderID}", $"Table {r.TableNumber}") + "\n" +
            $"Server: {r.ServerName}\n" +
            r.OrderDate.ToString("MMM d, yyyy   h:mm tt") + "\n" +
            line;

        // items: "2 x Classic Burger       $31.98"
        var items = new StringBuilder();
        foreach (OrderLine l in r.Lines)
            items.AppendLine(Row($"{l.Quantity} x {l.Name}", Money(l.UnitPrice * l.Quantity)));
        lblItems.Text = items.ToString();

        // bottom part: subtotal, tax, total
        lblTotals.Text =
            line + "\n" +
            Row("Subtotal", Money(r.Subtotal)) + "\n" +
            Row($"{SettingsRepo.TaxLabel} ({r.TaxRate * 100:0.##}%)", Money(r.TaxAmount)) + "\n" +
            Row("TOTAL", Money(r.Total));
    }

    // puts text on the left and the price on the right of one line
    private static string Row(string left, string right)
    {
        int space = LineWidth - right.Length - 1;
        if (left.Length > space) left = left.Substring(0, space - 1) + "…";
        return left.PadRight(LineWidth - right.Length) + right;
    }

    private static string Money(decimal value) => "$" + value.ToString("0.00");
}