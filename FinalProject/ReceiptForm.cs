using System.Drawing.Printing;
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
        Theme.StyleButton(btnPrint, ButtonKind.Primary);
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

    // ---------- printing ----------

    // opens a print preview, the user can print or save as PDF from there
    private void btnPrint_Click(object sender, EventArgs e)
    {
        using var doc = new PrintDocument();
        doc.DocumentName = Text;
        doc.PrintPage += PrintReceipt;

        using var preview = new PrintPreviewDialog
        {
            Document = doc,
            Size = new Size(700, 850),
            StartPosition = FormStartPosition.CenterParent
        };
        preview.ShowDialog(this);
    }

    // draws the receipt on the paper, top to bottom
    private void PrintReceipt(object? sender, PrintPageEventArgs e)
    {
        Graphics g = e.Graphics!;
        using var titleFont = new Font("Segoe UI Semibold", 16f);
        using var monoFont = new Font("Consolas", 10f);
        using var thanksFont = new Font("Segoe UI", 11f, FontStyle.Italic);
        using var smallFont = new Font("Segoe UI", 8f);

        float x = e.MarginBounds.Left;
        float y = e.MarginBounds.Top;

        // restaurant name
        g.DrawString(lblRestaurant.Text, titleFont, Brushes.Black, x, y);
        y += 40;

        // the same text we show on screen: info, items, totals
        foreach (string text in new[] { lblInfo.Text, lblItems.Text, lblTotals.Text })
        {
            g.DrawString(text, monoFont, Brushes.Black, x, y);
            y += g.MeasureString(text, monoFont).Height + 8;
        }

        y += 12;
        g.DrawString(lblThanks.Text, thanksFont, Brushes.Black, x, y);
        y += 28;
        g.DrawString(lblPowered.Text, smallFont, Brushes.Gray, x, y);

        e.HasMorePages = false;   // receipt fits on one page
    }
}