namespace DBapplication;
public partial class CustomerForm : Form
{
    private bool updatingMenu;
    readonly List<BagLine> bag = new();
    private readonly Controller controller = Session.Desktop;

    public CustomerForm()
    {
        InitializeComponent();
        Bind(this, refresh, more, phone, logout, DisplayMenu);
        section.SelectedIndexChanged += (_, _) => { if (!updatingMenu && section.SelectedIndex >= 0) { search.Clear(); FilterMenu(); } };
        section.Click += (_, _) => search.Clear();
        search.TextChanged += (_, _) => FilterMenu();
        choose.Click += (_, _) => ConfigureItem();
        meals.DoubleClick += (_, _) => ConfigureItem();
        increase.Click+=(_,_)=>AdjustQuantity(1);
        decrease.Click+=(_,_)=>AdjustQuantity(-1);
        remove.Click += (_, _) => { if (basket.SelectedIndex >= 0) bag.RemoveAt(basket.SelectedIndex); UpdateBag(); };
        clear.Click += (_, _) => { bag.Clear(); UpdateBag(); };
        history.Click += (_, _) => { Fetch(); using var f = new OrdersForm(); f.ShowDialog(this); };
        Shown += (_, _) => pickup.Value = DateTime.Now.AddMinutes(20);
        checkout.Click += (_, _) =>
        {
            if (bag.Count == 0) { MessageBox.Show("Choose a meal first."); return; }
            var cart = JsonSerializer.Serialize(bag.Select(x => new { x.Item, x.Qty, x.Price }));
            if (!Perform(() => controller.PlaceOrder(cart, pickup.Value))) return;
            bag.Clear(); UpdateBag(); using var f = new OrdersForm(); f.ShowDialog(this);
        };
    }
    void DisplayMenu()
    {
        var old = section.Text;
        updatingMenu = true;
        section.Items.Clear();
        var order = new[] { "Pizza","Hot Sandwiches","Fries Sandwiches","Burgers","Wraps & Crepes","Rizo & Pasta","Breakfast","Egyptian Meals","Combos","Sides & Extras","Sweets","Hot Drinks","Cold Drinks" };
        var names = Rows("menu").Select(Shelf).Distinct().ToArray();
        foreach (var n in order.Concat(names).Distinct().Where(names.Contains)) section.Items.Add(n);
        section.SelectedIndex = section.Items.Count == 0 ? -1 : Math.Max(0, section.Items.IndexOf(old));
        updatingMenu = false;
        FilterMenu();
    }
    static string Shelf(JsonNode m) => m.S("name") is "Shamy Fries Sandwich" or "Syrian Fries Sandwich" ? "Fries Sandwiches" : Category(m);
    void FilterMenu()
    {
        bool searching = !string.IsNullOrWhiteSpace(search.Text);
        mealsLabel.Text = (searching ? "Search results" : section.Text) + "   /   EGP";
        var rows = Rows("menu").Where(m => searching ?
            (m.S("name") + " " + m.S("description")).Contains(search.Text.Trim(), StringComparison.OrdinalIgnoreCase)
            : Shelf(m)==section.Text).OrderBy(m=>m.S("name"));
        Fill(meals, rows, m => $"{m["name"]}   ·   EGP {m["price"]}   ·   {Availability(m)}");
    }
    static string Availability(JsonNode meal) => meal.S("portions") == "0"
        ? "Out of stock" : meal.S("portions") + " available";
    void ConfigureItem()
    {
        if (Pick(meals) is not JsonNode meal) return;
        if (meal.S("portions") == "0") { MessageBox.Show("This meal is out of stock."); return; }
        using var f = new QuantityForm();
        f.Configure(meal);
        if (f.ShowDialog(this) == DialogResult.OK && f.Selection != null)
        { bag.Add(f.Selection); UpdateBag(); }
    }
    void AdjustQuantity(int delta)
    {
        var i=basket.SelectedIndex;
        if(i<0) {MessageBox.Show("Select an item in your bag.");return;}
        bag[i]=bag[i] with {Qty=Math.Clamp(bag[i].Qty+delta,1,99)};
        UpdateBag();
        basket.SelectedIndex=i;
    }
    void UpdateBag()
    {
        basket.HorizontalScrollbar = true;
        basket.Items.Clear();
        foreach (var x in bag) basket.Items.Add($"{x.Qty} × {x.Label}  ·  EGP {x.Qty * x.Price:0.##}");
        total.Text = $"EGP {bag.Sum(x => x.Qty * x.Price):0.##}";
    }
}
