using FinalProject.Data;
using FinalProject.UI;
using MenuItem = FinalProject.Data.MenuItem;

namespace FinalProject;

public partial class ManagerForm : Form
{
    private readonly CrudView<MenuItem> _menuView = new();
    private readonly CrudView<User> _userView = new();
    private readonly CrudView<DiningTable> _tableView = new();
    private readonly DashboardView _dashboard = new();
    private readonly SalesHistoryView _sales = new();

    public ManagerForm()
    {
        InitializeComponent();
        if (Theme.AppIcon != null) Icon = Theme.AppIcon;
        Text = $"{Theme.AppName} - Manager";

        User user = Session.CurrentUser!;
        headerBar.Title = "Manager";
        headerBar.UserText = $"{user.FullName}  •  {user.Role}";
        headerBar.LogoutClicked += (s, e) =>
        {
            DialogResult = DialogResult.Retry;   // back to Login
            Close();
        };

        Theme.StyleButton(btnSaveSettings, ButtonKind.Primary);

        SetupDashboardTabs();
        SetupMenuTab();
        SetupUsersTab();
        SetupTablesTab();
        LoadSettings();
        Theme.StyleButton(btnResetData, ButtonKind.Danger);
    }

    // ================= Dashboard + sales history =================

    private void SetupDashboardTabs()
    {
        tabDashboard.Controls.Add(_dashboard);
        tabSales.Controls.Add(_sales);

        // load when the window opens, and again every time the tab is opened
        Shown += async (s, e) => await _dashboard.LoadAsync();
        tabMain.SelectedIndexChanged += async (s, e) =>
        {
            if (tabMain.SelectedTab == tabDashboard) await _dashboard.LoadAsync();
            else if (tabMain.SelectedTab == tabSales) await _sales.LoadAsync();
        };
    }

    // ================= Menu =================

    private void SetupMenuTab()
    {
        _menuView.ItemName = "menu item";
        _menuView.AddColumn("Name", "Name");
        _menuView.AddColumn("Category", "CategoryName", 140);
        _menuView.AddColumn("Price", "Price", 100, "$0.00", DataGridViewContentAlignment.MiddleRight);
        _menuView.AddColumn("In stock", "IsAvailable", 90);
        _menuView.AddColumn("On menu", "IsActive", 90);
        _menuView.AddColumn("Description", "Description");

        _menuView.Loader = includeRemoved => MenuRepo.GetItems(includeRemoved);
        _menuView.AddClicked += (s, e) => EditMenuItem(null);
        _menuView.EditClicked += (s, item) => EditMenuItem(item);
        _menuView.RemoveClicked += (s, item) => ToggleMenuItem(item);

        tabMenu.Controls.Add(_menuView);
        _menuView.Reload();
    }

    private void EditMenuItem(MenuItem? item)
    {
        List<Category> categories = MenuRepo.GetCategories();

        using var dlg = new EditDialog(item == null ? "Add menu item" : "Edit menu item");
        dlg.AddText("name", "Name", item?.Name);
        dlg.AddCombo("category", "Category", categories,
            c => item != null && ((Category)c).CategoryID == item.CategoryID);
        dlg.AddNumber("price", "Price ($)", item?.Price ?? 10m, 0m, 999m, 2, 0.25m);
        dlg.AddText("description", "Description", item?.Description, multiline: true);
        dlg.AddText("image", "Picture file (optional, e.g. Images/classic-burger.png)", item?.ImagePath);
        dlg.AddCheck("available", "In stock (uncheck when sold out today)", item?.IsAvailable ?? true);

        dlg.Validator = d =>
        {
            if (d.GetText("name") == "") return "Please enter a name.";
            if (d.GetCombo("category") == null) return "Please choose a category.";
            if (d.GetNumber("price") <= 0) return "Price must be more than $0.";
            return null;
        };

        if (dlg.ShowDialog(this) != DialogResult.OK) return;

        MenuItem edited = item ?? new MenuItem();
        edited.Name = dlg.GetText("name");
        edited.CategoryID = ((Category)dlg.GetCombo("category")!).CategoryID;
        edited.Price = dlg.GetNumber("price");
        edited.Description = NullIfEmpty(dlg.GetText("description"));
        edited.ImagePath = NullIfEmpty(dlg.GetText("image"));
        edited.IsAvailable = dlg.GetCheck("available");

        Try(() =>
        {
            if (item == null) ManagerRepo.AddMenuItem(edited);
            else ManagerRepo.UpdateMenuItem(edited);
        });
        _menuView.Reload();
    }

    private void ToggleMenuItem(MenuItem item)
    {
        if (item.IsActive && !Confirm(
                $"Remove \"{item.Name}\" from the menu?\n\n" +
                "Past orders keep their history. You can restore it later with 'Show removed'."))
            return;

        Try(() => ManagerRepo.SetMenuItemActive(item.ItemID, !item.IsActive));
        _menuView.Reload();
    }

    // ================= Staff =================

    private void SetupUsersTab()
    {
        _userView.ItemName = "staff member";
        _userView.AddColumn("Name", "FullName");
        _userView.AddColumn("Username", "Username", 180);
        _userView.AddColumn("Role", "Role", 130);
        _userView.AddColumn("Active", "IsActive", 90);

        _userView.Loader = includeRemoved => ManagerRepo.GetUsers(includeRemoved);
        _userView.AddClicked += (s, e) => EditUser(null);
        _userView.EditClicked += (s, u) => EditUser(u);
        _userView.RemoveClicked += (s, u) => ToggleUser(u);

        tabUsers.Controls.Add(_userView);
        _userView.Reload();
    }

    private void EditUser(User? u)
    {
        using var dlg = new EditDialog(u == null ? "Add staff member" : "Edit staff member");
        dlg.AddText("fullname", "Full name", u?.FullName);
        dlg.AddText("username", "Username (used to log in)", u?.Username);
        dlg.AddCombo("role", "Role", new object[] { "Server", "Cook", "Manager" },
            r => (string)r == (u?.Role ?? "Server"));
        dlg.AddText("password", u == null ? "Password" : "New password (leave empty to keep the current one)",
            "", password: true);

        dlg.Validator = d =>
        {
            string username = d.GetText("username");
            string password = d.GetText("password");

            if (d.GetText("fullname") == "") return "Please enter the full name.";
            if (username == "" || username.Contains(' ')) return "Username can't be empty or contain spaces.";
            if (ManagerRepo.UsernameTaken(username, u?.UserID)) return $"The username \"{username}\" is already taken.";
            if (u == null && password.Length < 4) return "Password must be at least 4 characters.";
            if (u != null && password.Length is > 0 and < 4) return "New password must be at least 4 characters.";
            if (u != null && u.UserID == Session.CurrentUser!.UserID && (string?)d.GetCombo("role") != "Manager")
                return "You can't remove your own manager role.";
            return null;
        };

        if (dlg.ShowDialog(this) != DialogResult.OK) return;

        User edited = u ?? new User();
        edited.FullName = dlg.GetText("fullname");
        edited.Username = dlg.GetText("username");
        edited.Role = (string)dlg.GetCombo("role")!;
        string newPassword = dlg.GetText("password");

        Try(() =>
        {
            if (u == null) ManagerRepo.AddUser(edited, newPassword);
            else ManagerRepo.UpdateUser(edited, newPassword == "" ? null : newPassword);
        });
        _userView.Reload();
    }

    private void ToggleUser(User u)
    {
        if (u.IsActive && u.UserID == Session.CurrentUser!.UserID)
        {
            MessageBox.Show("You can't remove your own account while you're logged in.", Theme.AppName,
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (u.IsActive && !Confirm($"Remove {u.FullName}?\n\nThey will no longer be able to log in."))
            return;

        Try(() => ManagerRepo.SetUserActive(u.UserID, !u.IsActive));
        _userView.Reload();
    }

    // ================= Tables =================

    private void SetupTablesTab()
    {
        _tableView.ItemName = "table";
        _tableView.AddColumn("Table #", "TableNumber", 110, null, DataGridViewContentAlignment.MiddleCenter);
        _tableView.AddColumn("Seats", "Seats", 90, null, DataGridViewContentAlignment.MiddleCenter);
        _tableView.AddColumn("Current status", "Status");
        _tableView.AddColumn("Active", "IsActive", 90);

        _tableView.Loader = includeRemoved => ManagerRepo.GetTables(includeRemoved);
        _tableView.AddClicked += (s, e) => EditTable(null);
        _tableView.EditClicked += (s, t) => EditTable(t);
        _tableView.RemoveClicked += (s, t) => ToggleTable(t);

        tabTables.Controls.Add(_tableView);
        _tableView.Reload();
    }

    private void EditTable(DiningTable? t)
    {
        using var dlg = new EditDialog(t == null ? "Add table" : $"Edit table {t.TableNumber}");
        dlg.AddNumber("number", "Table number", t?.TableNumber ?? ManagerRepo.NextTableNumber(), 1, 999);
        dlg.AddNumber("seats", "Seats", t?.Seats ?? 4, 1, 20);

        dlg.Validator = d =>
        {
            int number = (int)d.GetNumber("number");
            if (ManagerRepo.TableNumberTaken(number, t?.TableID))
                return $"Table {number} already exists (it may be removed - check 'Show removed').";
            return null;
        };

        if (dlg.ShowDialog(this) != DialogResult.OK) return;

        int number = (int)dlg.GetNumber("number");
        int seats = (int)dlg.GetNumber("seats");

        Try(() =>
        {
            if (t == null) ManagerRepo.AddTable(number, seats);
            else ManagerRepo.UpdateTable(t.TableID, number, seats);
        });
        _tableView.Reload();
    }

    private void ToggleTable(DiningTable t)
    {
        if (t.IsActive && (t.Status == "Occupied" || ManagerRepo.TableHasOpenOrder(t.TableID)))
        {
            MessageBox.Show($"Table {t.TableNumber} has guests or an open order. Clear it first.",
                Theme.AppName, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (t.IsActive && !Confirm($"Remove table {t.TableNumber} from the floor plan?"))
            return;

        Try(() => ManagerRepo.SetTableActive(t.TableID, !t.IsActive));
        _tableView.Reload();
    }

    // ================= Settings =================

    private void LoadSettings()
    {
        try
        {
            txtRestaurantName.Text = SettingsRepo.Get("RestaurantName", Theme.RestaurantName);
            numTaxRate.Value = Math.Clamp(SettingsRepo.TaxRate * 100m, numTaxRate.Minimum, numTaxRate.Maximum);
            txtTaxLabel.Text = SettingsRepo.TaxLabel;
            lblSettingsSaved.Text = "";
        }
        catch (Exception ex)
        {
            lblSettingsSaved.ForeColor = Theme.StatusLate;
            lblSettingsSaved.Text = "Could not load settings: " + ex.Message;
        }
    }

    private void btnSaveSettings_Click(object sender, EventArgs e)
    {
        string name = txtRestaurantName.Text.Trim();
        string taxLabel = txtTaxLabel.Text.Trim();

        if (name == "" || taxLabel == "")
        {
            lblSettingsSaved.ForeColor = Theme.StatusLate;
            lblSettingsSaved.Text = "Restaurant name and tax name can't be empty.";
            return;
        }

        try
        {
            SettingsRepo.Set("RestaurantName", name);
            SettingsRepo.TaxRate = numTaxRate.Value / 100m;
            SettingsRepo.Set("TaxLabel", taxLabel);

            Theme.LoadFromDb();      // update the name everywhere
            headerBar.Invalidate();

            lblSettingsSaved.ForeColor = Theme.StatusReady;
            lblSettingsSaved.Text = $"Saved at {DateTime.Now:h:mm tt}. New orders will use {taxLabel} " +
                                    $"{numTaxRate.Value:0.##}%. Past orders keep their original tax.";
        }
        catch (Exception ex)
        {
            lblSettingsSaved.ForeColor = Theme.StatusLate;
            lblSettingsSaved.Text = "Could not save: " + ex.Message;
        }
    }

    // ================= Helpers =================

    private bool Confirm(string message) =>
        MessageBox.Show(message, Theme.AppName, MessageBoxButtons.YesNo,
            MessageBoxIcon.Question) == DialogResult.Yes;

    private void Try(Action action)
    {
        try
        {
            action();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Could not save:\n\n" + ex.Message, "Error",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private static string? NullIfEmpty(string s) => string.IsNullOrWhiteSpace(s) ? null : s;

    private void button1_Click(object sender, EventArgs e)
    {

    }

    private void btnResetData_Click(object sender, EventArgs e)
    {
        // ask first, this deletes everything
        var answer = MessageBox.Show(
            "This deletes all orders and changes and loads the sample data again.\n\nContinue?",
            Theme.AppName, MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
        if (answer != DialogResult.Yes) return;

        try
        {
            Db.Reset();   // deletes restaurant.db and builds it again
            MessageBox.Show("Done! You'll be logged out now.", Theme.AppName,
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            // log out so every screen loads the fresh data
            DialogResult = DialogResult.Retry;
            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Could not reset:\n\n" + ex.Message, "Error",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}