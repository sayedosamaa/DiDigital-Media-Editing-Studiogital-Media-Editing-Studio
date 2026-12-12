using MediaStudio.Core.Accounts;
using MediaStudio.Module1.Accounts;

namespace MediaStudio.App.Forms;

/// <summary>
/// Sign in as a registered user, or create a new account.
/// </summary>
internal sealed class LoginForm : Form
{
    private readonly AccountService _accounts;

    private readonly ListBox _users = new()
    {
        Dock = DockStyle.Fill,
        IntegralHeight = false,
        BorderStyle = BorderStyle.FixedSingle,
        ItemHeight = 22
    };
    private readonly TextBox _name = new() { PlaceholderText = "Full name" };
    private readonly TextBox _email = new() { PlaceholderText = "name@example.com" };

    public LoginForm(AccountService accounts)
    {
        _accounts = accounts;

        Ui.ApplyFormDefaults(this, "Media Studio - Sign in", new Size(780, 470));
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;

        var signIn = Ui.PrimaryButton("Sign in");
        signIn.Click += (_, _) => SignIn();
        _users.DoubleClick += (_, _) => SignIn();
        AcceptButton = signIn;

        var register = Ui.SecondaryButton("Create account");
        register.Click += (_, _) => Register();

        var signInColumn = Ui.Column(
            Ui.Section("Sign in as"),
            _users,
            Ui.Row(signIn));

        var registerColumn = Ui.Column(
            Ui.Section("New here? Create an account"),
            Ui.FieldLabel("Name"),
            _name,
            Ui.FieldLabel("Email"),
            _email,
            Ui.Row(register),
            Ui.Hint("Demo accounts: Ahmed, Mona, Sara, Omar and Karim. " +
                    "Roles (Owner, Editor, Reviewer, Publisher) are given per project.", 300));

        var body = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, Padding = new Padding(4) };
        body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55));
        body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45));
        body.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        body.Controls.Add(signInColumn, 0, 0);
        body.Controls.Add(registerColumn, 1, 0);

        var (header, _, _) = Ui.Header("Digital Media Studio", "Sign in to open your projects");
        Controls.Add(Ui.Page(header, body));

        LoadUsers();
    }

    private void LoadUsers(User? select = null)
    {
        _users.Items.Clear();
        foreach (var user in _accounts.GetAllUsers())
            _users.Items.Add(user);

        if (select is not null)
            _users.SelectedItem = select;
        else if (_users.Items.Count > 0)
            _users.SelectedIndex = 0;
    }

    private void SignIn()
    {
        if (_users.SelectedItem is not User user)
        {
            Ui.Info(this, "Choose a user from the list first.", "Sign in");
            return;
        }

        if (Ui.Run(this, () => _accounts.Login(user.Email)))
        {
            DialogResult = DialogResult.OK;
            Close();
        }
    }

    private void Register()
    {
        User? created = null;
        if (!Ui.Run(this, () => created = _accounts.Register(_name.Text, _email.Text)))
            return;

        _name.Clear();
        _email.Clear();
        LoadUsers(created);
        Ui.Info(this, $"Account created for {created!.Name}. Select it and click Sign in.", "Account created");
    }
}
