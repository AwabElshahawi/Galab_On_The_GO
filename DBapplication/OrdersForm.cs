namespace DBapplication;
public partial class OrdersForm : Form
{
    private readonly Controller controller = Session.Desktop;

    public OrdersForm()
    {
        InitializeComponent();
        Watch(this, ShowOrders);
        tickets.SelectedIndexChanged += (_, _) => ReadTicket();
        cancelOrder.Click += (_, _) => { if (Perform(() => controller.UpdateOrder(Pick(tickets).S("id"), "cancel"))) ShowOrders(); };
        review.Click += (_, _) => { if (Pick(tickets) is { } order) NativeViews.Rate(this, order); };
        tickets.DoubleClick += (_, _) => NativeViews.Order(this, Pick(tickets).S("id"));
        close.Click += (_, _) => Close();
        CancelButton = close;
    }
    void ShowOrders() { Fill(tickets, Rows("orders"), Ticket); ReadTicket(); }
    void ReadTicket()
    {
        var o = Pick(tickets);
        details.Text = Receipt(o);
        cancelOrder.Enabled = o.S("status") == "New"; review.Enabled = o.S("status") == "Collected";
    }
}
