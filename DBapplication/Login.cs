namespace DBapplication;
public partial class Login : Form
{
    bool signingUp;
    private readonly Controller controller = Session.Desktop;

    public Login()
    {
        InitializeComponent();
        Shown += (_, _) => ShowMode();
        switchMode.Click += (_, _) => { signingUp = !signingUp; ShowMode(); };
        submit.Click += (_, _) => EnterAccount();
        AcceptButton = submit;
    }
    void ShowMode()
    {
        bool setup = State["setup"]?.GetValue<bool>() == true;
        signingUp = setup || signingUp;
        usernameLabel.Visible = username.Visible = fullNameLabel.Visible = fullName.Visible = mobile.Visible = mobileLabel.Visible = signingUp;
        switchMode.Visible = !setup;
        switchMode.Text = signingUp ? "Back to sign in" : "Create customer account";
        mode.Text = setup ? "First administrator" : signingUp ? "Join Galab" : "Welcome back";
        emailLabel.Text=signingUp?"Email address":"Username or email";
        submit.Text = signingUp ? "Create account" : "Sign in";
        feedback.Text = setup ? "Register the first administrator here." : "";
    }
    void EnterAccount()
    {
        if (!Perform(() =>
        {
            if (signingUp) controller.Register(fullName.Text, mobile.Text, email.Text, password.Text, username.Text);
            else controller.Login(email.Text, password.Text);
        })) return;
        password.Clear();
        using Form screen = State["user"].S("role") switch
        {
            "Kitchen" => new KitchenForm(),
            "Cashier" => new CashierForm(),
            "Admin" => new AdminForm(),
            _ => new CustomerForm()
        };
        Hide();
        try { screen.ShowDialog(); }
        finally { Perform(controller.Logout); signingUp = false; ShowMode(); Show(); }
    }
}
