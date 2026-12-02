using System.ComponentModel;

namespace FinalProject.UI;

// Reusable list screen: a toolbar (Add, Edit, Remove/Restore, Search, Show removed) and a grid
public class CrudView<T> : UserControl where T : class
{
    private static readonly Font RemovedFont = new("Segoe UI", 10f, FontStyle.Italic);

    private readonly DataGridView _grid = new();
    private readonly Button _add = new();
    private readonly Button _edit = new();
    private readonly Button _remove = new();
    private readonly TextBox _search = new();
    private readonly CheckBox _showRemoved = new();
    private List<T> _all = new();
    private string _itemName = "item";

    // Loads the data; the bool says whether to include removed rows
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Func<bool, IEnumerable<T>>? Loader { get; set; }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string ItemName
    {
        get => _itemName;
        set { _itemName = value; _add.Text = "+ Add " + value; }
    }

    public event EventHandler? AddClicked;
    public event EventHandler<T>? EditClicked;
    public event EventHandler<T>? RemoveClicked;   // also used for Restore

    public T? Selected => _grid.CurrentRow?.DataBoundItem as T;

    public CrudView()
    {
        Dock = DockStyle.Fill;
        BackColor = Theme.Cream;
        Padding = new Padding(16, 8, 16, 16);

        // ---- Toolbar ----
        _add.Size = new Size(190, 38);
        _add.Text = "+ Add item";
        Theme.StyleButton(_add, ButtonKind.Primary);

        _edit.Size = new Size(100, 38);
        _edit.Text = "Edit";
        Theme.StyleButton(_edit, ButtonKind.Secondary);

        _remove.Size = new Size(110, 38);
        _remove.Text = "Remove";
        Theme.StyleButton(_remove, ButtonKind.Danger);

        _search.PlaceholderText = "Search...";
        _search.Width = 240;
        _search.Font = new Font("Segoe UI", 11f);
        _search.Margin = new Padding(24, 6, 0, 0);

        _showRemoved.Text = "Show removed";
        _showRemoved.AutoSize = true;
        _showRemoved.Margin = new Padding(16, 11, 0, 0);

        var bar = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 54, WrapContents = false };
        bar.Controls.AddRange(new Control[] { _add, _edit, _remove, _search, _showRemoved });

        // ---- Grid ----
        _grid.Dock = DockStyle.Fill;
        _grid.AutoGenerateColumns = false;
        _grid.AllowUserToAddRows = false;
        _grid.AllowUserToDeleteRows = false;
        _grid.AllowUserToResizeRows = false;
        _grid.ReadOnly = true;
        _grid.MultiSelect = false;
        _grid.RowHeadersVisible = false;
        _grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        _grid.BackgroundColor = Theme.Surface;
        _grid.BorderStyle = BorderStyle.None;
        _grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        _grid.GridColor = Theme.Border;
        _grid.EnableHeadersVisualStyles = false;
        _grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        _grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        _grid.ColumnHeadersHeight = 38;
        _grid.ColumnHeadersDefaultCellStyle.BackColor = Theme.Charcoal;
        _grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        _grid.ColumnHeadersDefaultCellStyle.Font = Theme.BodyBold;
        _grid.ColumnHeadersDefaultCellStyle.Padding = new Padding(6, 0, 0, 0);
        _grid.DefaultCellStyle.Font = Theme.Body;
        _grid.DefaultCellStyle.Padding = new Padding(6, 0, 0, 0);
        _grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(253, 236, 228);
        _grid.DefaultCellStyle.SelectionForeColor = Theme.TextDark;
        _grid.RowTemplate.Height = 36;

        Controls.Add(_grid);
        Controls.Add(bar);

        // ---- Events ----
        _add.Click += (s, e) => AddClicked?.Invoke(this, EventArgs.Empty);
        _edit.Click += (s, e) => { if (Selected is T item) EditClicked?.Invoke(this, item); };
        _remove.Click += (s, e) => { if (Selected is T item) RemoveClicked?.Invoke(this, item); };
        _grid.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0 && Selected is T item) EditClicked?.Invoke(this, item); };
        _grid.SelectionChanged += (s, e) => UpdateButtons();
        _grid.CellFormatting += Grid_CellFormatting;
        _search.TextChanged += (s, e) => ApplyFilter();
        _showRemoved.CheckedChanged += (s, e) => Reload();
    }

    public void AddColumn(string header, string property, int width = 0, string? format = null,
                          DataGridViewContentAlignment align = DataGridViewContentAlignment.MiddleLeft)
    {
        var col = new DataGridViewTextBoxColumn
        {
            HeaderText = header,
            DataPropertyName = property,
            Name = property
        };
        if (width == 0) col.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        else col.Width = width;
        if (format != null) col.DefaultCellStyle.Format = format;
        col.DefaultCellStyle.Alignment = align;
        _grid.Columns.Add(col);
    }

    public void Reload()
    {
        if (Loader == null) return;
        try
        {
            _all = Loader(_showRemoved.Checked).ToList();
        }
        catch (Exception ex)
        {
            _all = new List<T>();
            MessageBox.Show("Could not load data:\n\n" + ex.Message, "Error",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        ApplyFilter();
    }

    // Search across every visible column
    private void ApplyFilter()
    {
        string q = _search.Text.Trim();
        var props = _grid.Columns.Cast<DataGridViewColumn>()
                         .Select(c => typeof(T).GetProperty(c.DataPropertyName))
                         .Where(p => p != null)
                         .ToList();

        List<T> rows = q.Length == 0
            ? _all
            : _all.Where(item => props.Any(p =>
                  (p!.GetValue(item)?.ToString() ?? "").Contains(q, StringComparison.OrdinalIgnoreCase)))
                  .ToList();

        _grid.DataSource = null;
        _grid.DataSource = rows;
        UpdateButtons();
    }

    private static bool IsActive(T item) =>
        typeof(T).GetProperty("IsActive")?.GetValue(item) as bool? ?? true;

    private void UpdateButtons()
    {
        T? item = Selected;
        _edit.Enabled = item != null;
        _remove.Enabled = item != null;

        bool restore = item != null && !IsActive(item);
        _remove.Text = restore ? "Restore" : "Remove";
        Theme.StyleButton(_remove, restore ? ButtonKind.Success : ButtonKind.Danger);
    }

    // Show true/false as Yes/No, and removed rows in gray italics
    private void Grid_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.Value is bool b)
        {
            e.Value = b ? "Yes" : "No";
            e.FormattingApplied = true;
        }

        if (e.RowIndex >= 0 && e.CellStyle != null &&
            _grid.Rows[e.RowIndex].DataBoundItem is T item && !IsActive(item))
        {
            e.CellStyle.ForeColor = Theme.TextMuted;
            e.CellStyle.Font = RemovedFont;
        }
    }
}