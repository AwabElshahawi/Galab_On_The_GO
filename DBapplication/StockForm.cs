namespace DBapplication;
public partial class StockForm : Form
{
    private readonly Controller controller = Session.Desktop;

    public StockForm()
    {
        InitializeComponent();
        Watch(this, Reload);
        suppliersButton.Click += (_, _) => NativeViews.Suppliers(this);
        ingredientsButton.Click += (_, _) => NativeViews.Ingredients(this);
        recipesButton.Click += (_, _) => NativeViews.Recipes(this);
        purchasesButton.Click += (_, _) => NativeViews.Purchases(this);
        activityButton.Click += (_, _) => NativeViews.Grid(this, "Stock movements and shortages", "log",
            ("created","Date"), ("name","Ingredient"), ("kind","Movement"), ("delta","Change"),
            ("staff","Recorded by"), ("note","Note"));
        receive.Click += (_, _) => Change("receive");
        adjust.Click += (_, _) => Change("adjust");
        report.Click += (_, _) => Change("shortage");
        close.Click += (_, _) => Close();
        CancelButton = close;
    }
    void Reload()
    {
        bool admin = State["user"].S("role") == "Admin";
        report.Visible = !admin;
        suppliersButton.Visible = ingredientsButton.Visible = recipesButton.Visible = purchasesButton.Visible = admin;
        receive.Visible = adjust.Visible = supplier.Visible = supplierLabel.Visible = cost.Visible = costLabel.Visible = qty.Visible = qtyLabel.Visible = admin;
        if (admin) Fill(supplier, Rows("vendors"), x => x.S("name"));
        Fill(stock, Rows("stock"), x => $"{x["name"]}   ·   {x["stock"]} {x["unit"]}  (min {x["minimum"]}){((int)x["stock"]! <= (int)x["minimum"]! ? "  · LOW STOCK" : "")}");
    }
    void Change(string action)
    {
        if (Perform(() => controller.UpdateInventory(action, Pick(stock).S("id"), Pick(supplier).S("id"), qty.Text, cost.Text, note.Text)))
        { Reload(); note.Clear(); MessageBox.Show("Stock log updated."); }
    }
}
