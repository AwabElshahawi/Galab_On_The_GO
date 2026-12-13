namespace DBapplication;
public partial class AdminForm : Form
{
    private readonly Controller controller = Session.Desktop;

    public AdminForm()
    {
        InitializeComponent();
        Bind(this, refresh, more, phone, logout, Summary);
        menu.Click += (_, _) => OpenPanel(new MenuEditorForm());
        team.Click += (_, _) => OpenPanel(new TeamForm());
        inventory.Click += (_, _) => OpenPanel(new StockForm());
        report.Click += (_, _) => NativeViews.Reports(this, true);
        reviews.Click += (_, _) => NativeViews.Grid(this, "Customer reviews", "reviews",
            ("name","Meal"), ("rating","Rating"), ("comment","Comment"), ("created","Date"));
        openOrder.Click += (_, _) => NativeViews.Order(this, Pick(tickets).S("id"));
        tickets.DoubleClick += (_, _) => NativeViews.Order(this, Pick(tickets).S("id"));
        tickets.SelectedIndexChanged += (_, _) => { var t = Pick(tickets); approve.Enabled = t?["paid"] != null && t["approver"] == null; };
        approve.Click += (_, _) =>
        {
            var ticket = Pick(tickets);
            if (ticket == null) return;
            if (MessageBox.Show("Authorize a full refund for " + Ticket(ticket) + "?", "Galab", MessageBoxButtons.YesNo) == DialogResult.Yes
                && Perform(() => controller.UpdateOrder(ticket.S("id"), "approve"))) Summary();
        };
    }
    void OpenPanel(Form form) { using (form) form.ShowDialog(this); Summary(); }
    void Summary()
    {
        var today = State.S("today");
        var all = Rows("transactions");
        var net = all.Where(t => t.S("paid").StartsWith(today)).Sum(t => t.Money("amount"))
               - all.Where(t => t.S("refunded").StartsWith(today)).Sum(t => t.Money("amount"));
        sales.Text = $"  EGP {net:0.##}";
        orders.Text = "  " + Rows("orders").Count(o => o.S("placed").StartsWith(today));
        low.Text = "  " + Rows("stock").Count(i => (int)i["stock"]! <= (int)i["minimum"]!);
        approve.Enabled = false;
        Fill(tickets, Rows("orders"), t => Ticket(t) + (t["paid"] != null ? "  · Paid" : ""));
        var selected = Pick(tickets);
        approve.Enabled = selected?["paid"] != null && selected["approver"] == null;
    }
}
