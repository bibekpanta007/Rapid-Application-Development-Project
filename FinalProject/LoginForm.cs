using System.ComponentModel;
using FinalProject.Data;
using FinalProject.UI;

namespace FinalProject;

public partial class LoginForm : Form
{
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public User? LoggedInUser { get; private set; }

    public LoginForm()
    {
        InitializeComponent();

        // branding from code / database
        if (Theme.AppIcon != null) Icon = Theme.AppIcon;
        picLogo.Image = Theme.Logo;
        lblBrandName.Text = Theme.AppName;
        lblTagline.Text = Theme.Tagline;
        lblWelcome.Text = "Welcome to " + Theme.RestaurantName;
        Theme.StyleButton(btnLogin, ButtonKind.Primary);

        // keep everything centered when the window size changes
        Resize += (s, e) => CenterLayout();
        CenterLayout();
        // put the cursor in username so staff can type right away
        Shown += (s, e) => txtUsername.Focus();
    }

    // keep the logo and the login box in the middle of each side
    private void CenterLayout()
    {
        // left side is 40% of the window
        pnlBrand.Width = ClientSize.Width * 40 / 100;

        // center logo, name and tagline in the left side
        int top = (pnlBrand.Height - 280) / 2;
        picLogo.Location = new Point((pnlBrand.Width - picLogo.Width) / 2, top);
        lblBrandName.SetBounds(0, top + 200, pnlBrand.Width, 50);
        lblTagline.SetBounds(0, top + 250, pnlBrand.Width, 30);

        // center the login box in the right side
        int rightWidth = ClientSize.Width - pnlBrand.Width;
        pnlLogin.Location = new Point(
            pnlBrand.Width + (rightWidth - pnlLogin.Width) / 2,
            (ClientSize.Height - pnlLogin.Height) / 2);
    }

    private void btnLogin_Click(object sender, EventArgs e)
    {
        lblError.Text = "";

        if (string.IsNullOrWhiteSpace(txtUsername.Text) || string.IsNullOrEmpty(txtPassword.Text))
        {
            lblError.Text = "Please enter your username and password.";
            return;
        }

        try
        {
            User? user = UserRepo.Authenticate(txtUsername.Text, txtPassword.Text);
            if (user == null)
            {
                lblError.Text = "Incorrect username or password.";
                txtPassword.Clear();
                txtPassword.Focus();
                return;
            }

            LoggedInUser = user;
            DialogResult = DialogResult.OK;   // closes the form and tells Program it worked
        }
        catch (Exception ex)
        {
            lblError.Text = "Database error: " + ex.Message;
        }
    }

    private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
    {
        // show or hide the password
        txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
    }

    
}