using System.Text;
using FinalProject.Data;
using FinalProject.UI;

namespace FinalProject;

public partial class ReceiptForm : Form
{
    // how many characters fit on one receipt line
    private const int LineWidth = 44;

    // receipt for one order (used in sales history)
    public ReceiptForm(int orderId)
    {
        InitializeComponent();
        Setup();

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

    // receipt that is already loaded (used for a table's full bill)
    public ReceiptForm(Receipt receipt)
    {
        InitializeComponent();
        Setup();
        ShowReceipt(receipt);
    }

    // things both constructors need
    private void Setup()
    {
        if (Theme.AppIcon != null) Icon = Theme.AppIcon;
        Theme.StyleButton(btnClose, ButtonKind.Secondary);
        btnClose.Click += (s, e) => Close();

        lblRestaurant.Text = Theme.RestaurantName;
        lblPowered.Text = "Powered by " + Theme.AppName;
    }

    private void ShowReceipt(Receipt r)
    {
        // one order: "Order #2431", more orders: "Orders #2431, #2440"
        string orders = r.OrderIDs.Count > 1
            ? "Orders #" + string.Join(", #", r.OrderIDs)
            : $"Order #{r.OrderID}";

        Text = $"Receipt - Table {r.TableNumber}";
        string line = new string('-', LineWidth);

        // top part: order, table, server, date
        lblInfo.Text =
            Row(orders, $"Table {r.TableNumber}") + "\n" +
            $"Server: {r.ServerName}\n" +
            r.OrderDate.ToString("MMM d, yyyy   h:mm tt") + "\n" +
            line;

        // items: "2 x Classic Burger       $31.98"
        var items = new StringBuilder();
        foreach (OrderLine l in r.Lines)
            items.AppendLine(Row($"{l.Quantity} x {l.Name}", Money(l.UnitPrice * l.Quantity)));
        lblItems.Text = items.ToString();

        // if the tax rate changed between orders, don't show one %
        string taxText = r.MixedTax
            ? SettingsRepo.TaxLabel
            : $"{SettingsRepo.TaxLabel} ({r.TaxRate * 100:0.##}%)";

        // bottom part: subtotal, tax, total
        lblTotals.Text =
            line + "\n" +
            Row("Subtotal", Money(r.Subtotal)) + "\n" +
            Row(taxText, Money(r.TaxAmount)) + "\n" +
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