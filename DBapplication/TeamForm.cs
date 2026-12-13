namespace DBapplication;
public partial class TeamForm : Form
{
    private readonly Controller controller = Session.Desktop;

    public TeamForm()
    {
        InitializeComponent();
        role.Items.AddRange(new object[] { "Kitchen", "Cashier", "Admin" }); role.SelectedIndex = 0;
        Shown += (_, _) => Reload();
        create.Click += (_, _) =>
        {
            if (Perform(() => controller.CreateEmployee(fullName.Text, email.Text, password.Text, role.Text, username.Text)))
            { username.Clear();fullName.Clear(); password.Clear(); email.Clear(); Reload(); }
        };
        toggle.Click += (_, _) => { if (Pick(staff) != null && Perform(() => controller.ToggleEmployee(Pick(staff).S("id")))) Reload(); };
        close.Click += (_, _) => Close();
        CancelButton = close;
    }
    void Reload() => Fill(staff, Rows("staff").Where(x => x.S("id") != State["user"].S("id") && !x.S("email").EndsWith("@example.invalid")),
        x => x.S("name") + " · " + x["role"] + " · " + x["username"] + (x.S("active") == "0" ? " (disabled)" : ""));
}
