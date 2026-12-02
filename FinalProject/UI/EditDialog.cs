using System.ComponentModel;

namespace FinalProject.UI;

// A simple popup form: add fields with AddText/AddNumber/AddCombo/AddCheck, then ShowDialog()
public class EditDialog : Form
{
    private const int FieldWidth = 360;

    private readonly FlowLayoutPanel _body;
    private readonly Label _error;
    private readonly FlowLayoutPanel _buttons;
    private readonly Dictionary<string, Control> _fields = new();

    // Returns an error message, or null if everything is valid
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Func<EditDialog, string?>? Validator { get; set; }

    public EditDialog(string title)
    {
        Theme.ApplyForm(this);
        Text = title;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        AutoSize = true;
        AutoSizeMode = AutoSizeMode.GrowAndShrink;
        Padding = new Padding(0, 0, 24, 16);

        _body = new FlowLayoutPanel
        {
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Location = new Point(24, 16)
        };
        Controls.Add(_body);

        _body.Controls.Add(new Label
        {
            Text = title,
            Font = Theme.Heading,
            AutoSize = true,
            Margin = new Padding(0, 0, 0, 10)
        });

        _error = new Label
        {
            AutoSize = false,
            Size = new Size(FieldWidth, 40),
            ForeColor = Theme.StatusLate,
            Margin = new Padding(0, 6, 0, 0)
        };

        var save = new Button { Text = "Save", Size = new Size(120, 40) };
        Theme.StyleButton(save, ButtonKind.Primary);
        save.Click += Save_Click;

        var cancel = new Button { Text = "Cancel", Size = new Size(100, 40), DialogResult = DialogResult.Cancel };
        Theme.StyleButton(cancel, ButtonKind.Secondary);

        _buttons = new FlowLayoutPanel
        {
            FlowDirection = FlowDirection.RightToLeft,
            Size = new Size(FieldWidth, 46),
            Margin = Padding.Empty
        };
        _buttons.Controls.Add(save);
        _buttons.Controls.Add(cancel);

        AcceptButton = save;
        CancelButton = cancel;
    }

    // The error label and buttons go after all the fields
    protected override void OnLoad(EventArgs e)
    {
        _body.Controls.Add(_error);
        _body.Controls.Add(_buttons);
        base.OnLoad(e);
    }

    private void Save_Click(object? sender, EventArgs e)
    {
        string? error = Validator?.Invoke(this);
        if (error != null)
        {
            _error.Text = error;
            return;
        }
        DialogResult = DialogResult.OK;
    }

    // ---------- Adding fields ----------

    private T AddField<T>(string key, string? label, T control) where T : Control
    {
        if (!string.IsNullOrEmpty(label))
        {
            _body.Controls.Add(new Label
            {
                Text = label,
                AutoSize = true,
                Font = Theme.BodyBold,
                Margin = new Padding(0, 8, 0, 3)
            });
        }
        control.Width = FieldWidth;
        control.Margin = new Padding(0, 0, 0, 4);
        _body.Controls.Add(control);
        _fields[key] = control;
        return control;
    }

    public TextBox AddText(string key, string label, string? value = "", bool password = false, bool multiline = false)
    {
        var tb = new TextBox
        {
            Text = value ?? "",
            UseSystemPasswordChar = password,
            Multiline = multiline,
            Font = new Font("Segoe UI", 11f)
        };
        if (multiline) tb.Height = 64;
        return AddField(key, label, tb);
    }

    public NumericUpDown AddNumber(string key, string label, decimal value, decimal min, decimal max,
                                   int decimals = 0, decimal increment = 1)
    {
        var num = new NumericUpDown
        {
            Minimum = min,
            Maximum = max,
            DecimalPlaces = decimals,
            Increment = increment,
            Value = Math.Clamp(value, min, max),
            Font = new Font("Segoe UI", 11f)
        };
        return AddField(key, label, num);
    }

    public ComboBox AddCombo(string key, string label, IEnumerable<object> items, Func<object, bool>? isSelected = null)
    {
        var cb = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 11f) };
        foreach (object item in items)
        {
            int index = cb.Items.Add(item);
            if (isSelected != null && isSelected(item)) cb.SelectedIndex = index;
        }
        if (cb.SelectedIndex < 0 && cb.Items.Count > 0) cb.SelectedIndex = 0;
        return AddField(key, label, cb);
    }

    public CheckBox AddCheck(string key, string text, bool value)
    {
        var chk = new CheckBox { Text = text, Checked = value, Height = 30, Margin = new Padding(0, 8, 0, 0) };
        return AddField(key, null, chk);
    }

    // ---------- Reading values ----------

    public string GetText(string key) => ((TextBox)_fields[key]).Text.Trim();
    public decimal GetNumber(string key) => ((NumericUpDown)_fields[key]).Value;
    public object? GetCombo(string key) => ((ComboBox)_fields[key]).SelectedItem;
    public bool GetCheck(string key) => ((CheckBox)_fields[key]).Checked;
}