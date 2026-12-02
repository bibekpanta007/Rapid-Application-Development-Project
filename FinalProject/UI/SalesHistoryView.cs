using System.Globalization;
using System.Text;
using FinalProject.Data;

namespace FinalProject.UI;

// sales history: pick dates, see completed orders, export to csv
public class SalesHistoryView : UserControl
{
    private readonly DateTimePicker _from = new();
    private readonly DateTimePicker _to = new();
    private readonly Button _show = new();
    private readonly Button _export = new();
    private readonly Label _summary = new();
    private readonly DataGridView _grid = new();
    private List<SaleRow> _rows = new();
    private bool _loading;

    public SalesHistoryView()
    {
        Dock = DockStyle.Fill;
        BackColor = Theme.Cream;
        Padding = new Padding(16, 8, 16, 16);

        // ---- top bar with dates and buttons ----
        var bar = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 54, WrapContents = false };

        _from.Format = DateTimePickerFormat.Short;
        _to.Format = DateTimePickerFormat.Short;
        _from.Width = 130;
        _to.Width = 130;
        _from.Font = new Font("Segoe UI", 11f);
        _to.Font = new Font("Segoe UI", 11f);
        _from.Margin = new Padding(4, 8, 8, 0);
        _to.Margin = new Padding(4, 8, 12, 0);
        _from.Value = DateTime.Today.AddDays(-6);
        _to.Value = DateTime.Today;

        _show.Text = "Show";
        _show.Size = new Size(100, 38);
        Theme.StyleButton(_show, ButtonKind.Primary);
        _show.Click += async (s, e) => await LoadAsync();

        bar.Controls.Add(MakeLabel("From"));
        bar.Controls.Add(_from);
        bar.Controls.Add(MakeLabel("To"));
        bar.Controls.Add(_to);
        bar.Controls.Add(_show);

        // quick buttons
        bar.Controls.Add(MakeQuickButton("Today", 0));
        bar.Controls.Add(MakeQuickButton("Last 7 days", 6));
        bar.Controls.Add(MakeQuickButton("Last 30 days", 29));

        _export.Text = "Export CSV";
        _export.Size = new Size(120, 38);
        _export.Margin = new Padding(24, 3, 0, 0);
        Theme.StyleButton(_export, ButtonKind.Ghost);
        _export.Click += (s, e) => ExportCsv();
        bar.Controls.Add(_export);

        // ---- totals line ----
        _summary.Dock = DockStyle.Top;
        _summary.Height = 36;
        _summary.Font = Theme.SubHeading;
        _summary.TextAlign = ContentAlignment.MiddleLeft;
        _summary.Text = "Pick dates and click Show";

        // ---- grid ----
        Gfx.StyleGrid(_grid);
        _grid.Dock = DockStyle.Fill;
        AddColumn("Order #", nameof(SaleRow.OrderID), 90);
        AddColumn("Date", nameof(SaleRow.OrderDate), 170, "MMM d, yyyy  h:mm tt");
        AddColumn("Table", nameof(SaleRow.TableNumber), 80);
        AddColumn("Server", nameof(SaleRow.ServerName), 0);
        AddColumn("Items", nameof(SaleRow.Items), 80);
        AddColumn("Subtotal", nameof(SaleRow.Subtotal), 110, "$#,0.00", true);
        AddColumn("Tax", nameof(SaleRow.Tax), 90, "$#,0.00", true);
        AddColumn("Total", nameof(SaleRow.Total), 110, "$#,0.00", true);
        _grid.CellDoubleClick += (s, e) => ShowOrderItems(e.RowIndex);

        Controls.Add(_grid);
        Controls.Add(_summary);
        Controls.Add(bar);
    }

    private static Label MakeLabel(string text) => new()
    {
        Text = text,
        AutoSize = true,
        Font = Theme.BodyBold,
        Margin = new Padding(4, 14, 0, 0)
    };

    private Button MakeQuickButton(string text, int daysBack)
    {
        var b = new Button { Text = text, Size = new Size(text.Length > 6 ? 120 : 80, 38), Margin = new Padding(8, 3, 0, 0) };
        Theme.StyleButton(b, ButtonKind.Secondary);
        b.Click += async (s, e) =>
        {
            _from.Value = DateTime.Today.AddDays(-daysBack);
            _to.Value = DateTime.Today;
            await LoadAsync();
        };
        return b;
    }

    private void AddColumn(string header, string property, int width, string? format = null, bool right = false)
    {
        var col = new DataGridViewTextBoxColumn { HeaderText = header, DataPropertyName = property };
        if (width == 0) col.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        else col.Width = width;
        if (format != null) col.DefaultCellStyle.Format = format;
        if (right) col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        _grid.Columns.Add(col);
    }

    // gets the orders on a background thread
    public async Task LoadAsync()
    {
        if (_loading) return;
        _loading = true;
        _show.Enabled = false;
        _summary.Text = "Loading...";

        DateTime from = _from.Value.Date;
        DateTime to = _to.Value.Date;
        if (from > to) (from, to) = (to, from);   // swap if dates are backwards

        try
        {
            _rows = await Task.Run(() => DashboardRepo.GetSales(from, to));
            _grid.DataSource = null;
            _grid.DataSource = _rows;

            decimal sales = _rows.Sum(r => r.Total);
            decimal tax = _rows.Sum(r => r.Tax);
            decimal avg = _rows.Count == 0 ? 0 : sales / _rows.Count;
            _summary.Text = $"{_rows.Count} orders    ·    Sales ${sales:#,0.00}    ·    " +
                            $"Tax collected ${tax:#,0.00}    ·    Average ${avg:#,0.00}";
        }
        catch (Exception ex)
        {
            _summary.Text = "Could not load sales: " + ex.Message;
        }
        finally
        {
            _loading = false;
            _show.Enabled = true;
        }
    }

    // double click an order to see what was in it
    private void ShowOrderItems(int rowIndex)
    {
        if (rowIndex < 0 || rowIndex >= _rows.Count) return;
        SaleRow sale = _rows[rowIndex];

        try
        {
            var lines = OrderRepo.GetLines(sale.OrderID);
            var text = new StringBuilder();
            foreach (OrderLine l in lines)
                text.AppendLine($"{l.Quantity} x {l.Name}   ${l.UnitPrice * l.Quantity:0.00}");
            text.AppendLine();
            text.AppendLine($"Subtotal  ${sale.Subtotal:0.00}");
            text.AppendLine($"Tax         ${sale.Tax:0.00}");
            text.AppendLine($"Total      ${sale.Total:0.00}");

            MessageBox.Show(text.ToString(), $"Order #{sale.OrderID} - Table {sale.TableNumber}",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show("Could not load the order:\n\n" + ex.Message, "Error",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    // save what's in the grid to a csv file (opens in excel)
    private void ExportCsv()
    {
        if (_rows.Count == 0)
        {
            MessageBox.Show("Nothing to export. Click Show first.", Theme.AppName,
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        using var dlg = new SaveFileDialog
        {
            Filter = "CSV file (*.csv)|*.csv",
            FileName = $"sales_{_from.Value:yyyy-MM-dd}_to_{_to.Value:yyyy-MM-dd}.csv"
        };
        if (dlg.ShowDialog(this) != DialogResult.OK) return;

        var inv = CultureInfo.InvariantCulture;
        var csv = new StringBuilder();
        csv.AppendLine("OrderID,Date,Table,Server,Items,Subtotal,Tax,Total");
        foreach (SaleRow r in _rows)
        {
            csv.AppendLine(string.Join(",",
                r.OrderID,
                r.OrderDate.ToString("yyyy-MM-dd HH:mm", inv),
                r.TableNumber,
                "\"" + r.ServerName.Replace("\"", "\"\"") + "\"",
                r.Items,
                r.Subtotal.ToString("0.00", inv),
                r.Tax.ToString("0.00", inv),
                r.Total.ToString("0.00", inv)));
        }

        try
        {
            File.WriteAllText(dlg.FileName, csv.ToString());
            MessageBox.Show($"Saved {_rows.Count} orders to:\n{dlg.FileName}", Theme.AppName,
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show("Could not save the file:\n\n" + ex.Message, "Error",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
