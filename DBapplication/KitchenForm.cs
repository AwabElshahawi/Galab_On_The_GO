namespace DBapplication;
public partial class KitchenForm : Form
{
    private readonly Controller controller = Session.Desktop;

    private bool completed;
    public KitchenForm()
    {
        InitializeComponent();
        Bind(this, refresh, more, phone, logout, ShowQueue);
        tickets.SelectedIndexChanged += (_, _) => ReadTicket();
        history.Click+=(_,_)=>{completed=!completed;history.Text=completed?"Active queue":"Completed";Fetch();ShowQueue();};
        popular.Click += (_, _) => NativeViews.Grid(this, "Popular meals", "frequency",
            ("name", "Meal"), ("orders", "Orders"), ("units", "Portions"));
        tickets.DoubleClick += (_, _) => NativeViews.Order(this, Pick(tickets).S("id"));
        prepare.Click += (_, _) => Change("prepare");
        ready.Click += (_, _) => Change("ready");
        reject.Click += (_, _) => Change("reject");
        shortage.Click += (_, _) => { using var f = new StockForm(); f.ShowDialog(this); };
    }
    void ShowQueue()
    {
        Fill(tickets, Rows("orders").Where(t => completed ? t.S("status")=="Collected" : t.S("status") is "New" or "Preparing" or "Ready").OrderBy(t => t.S("due")), Ticket);
        ReadTicket();
    }
    void ReadTicket()
    {
        var o = Pick(tickets);
        details.Text = Receipt(o);
        prepare.Enabled = reject.Enabled = o.S("status") == "New";
        ready.Enabled = o.S("status") == "Preparing";
    }
    void Change(string action)
    {
        if (Perform(() => controller.UpdateOrder(Pick(tickets).S("id"), action))) ShowQueue();
    }
}
