namespace DBapplication;

public partial class QuantityForm : Form
{
    private JsonNode? meal;
    internal BagLine? Selection { get; private set; }

    public QuantityForm()
    {
        InitializeComponent();
        quantity.ValueChanged += (_, _) => ShowTotal();
        add.Click += (_, _) =>
        {
            if (meal == null) return;
            Selection = new BagLine((int)meal["id"]!, (int)quantity.Value, meal.Money(), meal.S("name"));
            DialogResult = DialogResult.OK;
        };
    }

    internal void Configure(JsonNode selected)
    {
        meal = selected;
        heading.Text = meal.S("name");
        ShowTotal();
    }

    private void ShowTotal()
    {
        if (meal != null) amount.Text = $"Total EGP {meal.Money() * quantity.Value:0.00}";
    }
}

internal record BagLine(int Item, int Qty, decimal Price, string Label);
