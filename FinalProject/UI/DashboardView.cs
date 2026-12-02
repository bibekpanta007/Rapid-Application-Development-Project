using FinalProject.Data;

namespace FinalProject.UI;

// manager dashboard: 4 number cards + sales chart + table chart + top items
public class DashboardView : UserControl
{
    private readonly StatCard _salesCard = new() { Title = "Sales today", Accent = Theme.Ember };
    private readonly StatCard _ordersCard = new() { Title = "Orders today", Accent = Theme.StatusReady };
    private readonly StatCard _avgCard = new() { Title = "Average order", Accent = Theme.Saffron };
    private readonly StatCard _monthCard = new() { Title = "Last 30 days", Accent = Theme.TableReserved };
    private readonly LineChart _salesChart = new() { Title = "Sales - last 30 days" };
    private readonly DonutChart _tablesChart = new() { Title = "Tables right now" };
    private readonly BarList _topItems = new() { Title = "Top items - last 30 days" };

    private readonly Label _status = new();
    private readonly Button _refresh = new();
    private bool _loading;

    public DashboardView()
    {
        Dock = DockStyle.Fill;
        BackColor = Theme.Cream;
        Padding = new Padding(16, 8, 16, 16);

        // top bar: title + last updated + refresh button
        var bar = new Panel { Dock = DockStyle.Top, Height = 52 };
        var heading = new Label
        {
            Text = "Today at a glance",
            Font = Theme.Heading,
            AutoSize = true,
            Location = new Point(6, 10)
        };
        _status.AutoSize = true;
        _status.ForeColor = Theme.TextMuted;
        _status.Location = new Point(250, 20);

        _refresh.Text = "Refresh";
        _refresh.Size = new Size(110, 36);
        _refresh.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        Theme.StyleButton(_refresh, ButtonKind.Secondary);
        _refresh.Click += async (s, e) => await LoadAsync();

        bar.Controls.Add(heading);
        bar.Controls.Add(_status);
        bar.Controls.Add(_refresh);
        bar.Resize += (s, e) => _refresh.Location = new Point(bar.Width - _refresh.Width - 8, 8);

        // grid layout: row 1 = cards, row 2 = line chart, row 3 = donut + top items
        var grid = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 4, RowCount = 3 };
        for (int i = 0; i < 4; i++)
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25f));
        grid.RowStyles.Add(new RowStyle(SizeType.Absolute, 120f));
        grid.RowStyles.Add(new RowStyle(SizeType.Percent, 55f));
        grid.RowStyles.Add(new RowStyle(SizeType.Percent, 45f));

        foreach (Control c in new Control[] { _salesCard, _ordersCard, _avgCard, _monthCard, _salesChart, _tablesChart, _topItems })
            c.Dock = DockStyle.Fill;

        grid.Controls.Add(_salesCard, 0, 0);
        grid.Controls.Add(_ordersCard, 1, 0);
        grid.Controls.Add(_avgCard, 2, 0);
        grid.Controls.Add(_monthCard, 3, 0);

        grid.Controls.Add(_salesChart, 0, 1);
        grid.SetColumnSpan(_salesChart, 4);

        grid.Controls.Add(_tablesChart, 0, 2);
        grid.SetColumnSpan(_tablesChart, 2);
        grid.Controls.Add(_topItems, 2, 2);
        grid.SetColumnSpan(_topItems, 2);

        Controls.Add(grid);
        Controls.Add(bar);
    }

    // loads everything on a background thread so the screen doesn't freeze
    public async Task LoadAsync()
    {
        if (_loading) return;
        _loading = true;
        _refresh.Enabled = false;
        _status.Text = "Loading...";

        try
        {
            DateTime from = DateTime.Today.AddDays(-29);

            var data = await Task.Run(() => new
            {
                Summary = DashboardRepo.GetSummary(),
                Days = DashboardRepo.GetDailyTotals(30),
                Tables = DashboardRepo.GetTableStatusCounts(),
                Top = DashboardRepo.GetTopItems(from, DateTime.Today, 6)
            });

            ShowData(data.Summary, data.Days, data.Tables, data.Top);
            _status.Text = $"Updated {DateTime.Now:h:mm tt}";
        }
        catch (Exception ex)
        {
            _status.Text = "Could not load dashboard: " + ex.Message;
        }
        finally
        {
            _loading = false;
            _refresh.Enabled = true;
        }
    }

    private void ShowData(DashboardSummary s, List<DayTotal> days, Dictionary<string, int> tables, List<ItemSales> top)
    {
        // sales today vs yesterday
        _salesCard.Value = $"${s.SalesToday:#,0.00}";
        if (s.SalesYesterday > 0)
        {
            decimal change = (s.SalesToday - s.SalesYesterday) / s.SalesYesterday * 100;
            _salesCard.Note = $"{(change >= 0 ? "+" : "")}{change:0}% vs yesterday (${s.SalesYesterday:#,0})";
            _salesCard.NoteColor = change >= 0 ? Theme.StatusReady : Theme.StatusLate;
        }
        else
        {
            _salesCard.Note = "no sales yesterday";
            _salesCard.NoteColor = Theme.TextMuted;
        }

        _ordersCard.Value = s.OrdersToday.ToString();
        _ordersCard.Note = $"{s.OpenOrders} open right now";

        _avgCard.Value = $"${s.AverageOrder:#,0.00}";
        _avgCard.Note = "per completed order";

        decimal monthTotal = days.Sum(d => d.Total);
        int monthOrders = days.Sum(d => d.Orders);
        _monthCard.Value = $"${monthTotal:#,0}";
        _monthCard.Note = $"{monthOrders} orders";

        _salesChart.SetData(days.Select(d => (d.Day.ToString("MMM d"), d.Total)));

        _tablesChart.SetData(new[]
        {
            ("Available", tables["Available"], Theme.TableAvailable),
            ("Occupied", tables["Occupied"], Theme.TableOccupied),
            ("Reserved", tables["Reserved"], Theme.TableReserved)
        }, "tables");

        _topItems.SetData(top.Select(t => (t.Name, t.Revenue, $"${t.Revenue:#,0}  ·  {t.Quantity} sold")));
    }
}
