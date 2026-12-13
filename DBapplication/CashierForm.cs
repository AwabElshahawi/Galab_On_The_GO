namespace DBapplication;
public partial class CashierForm : Form
{
    private readonly Controller controller = Session.Desktop;

    public CashierForm()
    {
        InitializeComponent();
        Bind(this, refresh, more, phone, logout, DisplayQueue);
        method.Items.AddRange(new object[] { "Cash", "Card" }); method.SelectedIndex = 0;
        tickets.SelectedIndexChanged += (_, _) => ReadTicket();
        shift.Click += (_, _) => NativeViews.Reports(this, false);
        pay.Click += (_, _) => Change("pay");
        collect.Click += (_, _) => Change("collect");
        refund.Click += (_, _) => Change("refund");
        print.Click += (_, _) => NativeViews.Print(this, "Galab On-The-Go\r\n" + details.Text);
        tickets.DoubleClick += (_, _) => NativeViews.Order(this, Pick(tickets).S("id"));
    }
    void DisplayQueue()
    {
        Fill(tickets, Rows("orders").Where(t => t.S("status") is "Ready" or "Collected")
            .OrderByDescending(t => t["approver"] != null).ThenByDescending(t => t.S("status") == "Ready"), t=>Ticket(t)+(t["paid"]!=null?" • Paid":t.S("status")=="Ready"?" • Unpaid":" • Refunded"));
        ReadTicket();
    }
    void ReadTicket()
    {
        var o = Pick(tickets);
        details.Text = Receipt(o);
        bool paid = o?["paid"] != null;
        pay.Enabled = method.Enabled = o.S("status") == "Ready" && !paid;
        refund.Enabled = paid && o?["approver"] != null;
        collect.Enabled = paid && !refund.Enabled && o.S("status") == "Ready";
        print.Enabled = paid;
    }
    void Change(string action)
    {
        var id = Pick(tickets).S("id");
        if (Perform(() => controller.UpdateOrder(id, action, method.Text)))
        {
            DisplayQueue();
            for (int i = 0; i < tickets.Items.Count; i++)
                if (((Choice)tickets.Items[i]).Row.S("id") == id) tickets.SelectedIndex = i;
        }
    }
}
