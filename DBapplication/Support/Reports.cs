using System.Globalization;
namespace DBapplication;

internal static partial class NativeViews
{
    internal static void Reports(Form owner, bool manager)
    {
        using var form = new ManagementForm(manager ? "Sales, expenses and orders" : "Daily cashier summary");
        var day = form.Field("Report date", new DateTimePicker { Format = DateTimePickerFormat.Short }, 150);
        var period = form.Field("Period", new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList }, 130);
        period.Items.AddRange(manager ? new object[] { "Daily", "Weekly", "Monthly" } : new object[] { "Daily" });
        period.SelectedIndex = 0;
        var view = form.Field("Show", new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList }, 160);
        view.Items.AddRange(manager ? new object[] { "Payments", "Purchases", "Orders", "Popular meals" } : new object[] { "Payments" });
        view.SelectedIndex = 0;
        static decimal Total(IEnumerable<JsonNode> entries, string key) => entries.Sum(t => t.Money(key));
        string summary = "";
        void Display()
        {
            DateTime from = day.Value.Date;
            if (period.Text == "Weekly") from = from.AddDays(-(((int)from.DayOfWeek + 6) % 7));
            if (period.Text == "Monthly") from = new DateTime(from.Year, from.Month, 1);
            DateTime until = period.Text switch { "Weekly" => from.AddDays(7), "Monthly" => from.AddMonths(1), _ => from.AddDays(1) };
            bool InRange(JsonNode row, string key) => DateTime.TryParse(row.S(key), CultureInfo.InvariantCulture,
                DateTimeStyles.None, out var date) && date >= from && date < until;
            var user = State["user"].S("id");
            var payments = Rows("transactions");
            var charges = payments.Where(t => InRange(t,"paid") && (manager || t.S("cashier") == user)).ToList();
            var refunds = payments.Where(t => InRange(t,"refunded") && (manager || t.S("operator") == user)).ToList();
            var purchases = Rows("expenses").Where(t => InRange(t,"received")).ToList();
            var orders = Rows("orders").Where(t => InRange(t,"placed")).ToList();
            decimal net = Total(charges,"amount") - Total(refunds,"amount");
            summary = $"{from:dd MMM yyyy} – {until.AddDays(-1):dd MMM yyyy}   |   Net receipts EGP {net:0.00}";
            if (manager) summary += $"   |   Purchases EGP {Total(purchases,"total"):0.00}   |   Orders {orders.Count}";
            form.Status(summary);
            switch (view.Text)
            {
                case "Purchases":
                    form.SetRows(purchases, ("id","Purchase"), ("received","Date"), ("supplier","Supplier"), ("total","Expense EGP"));
                    break;
                case "Orders":
                    form.SetRows(orders, ("id","Order"), ("name","Customer"), ("placed","Placed"), ("due","Pickup"), ("status","Status"), ("total","Total EGP"));
                    break;
                case "Popular meals":
                    var active = orders.Where(x => x.S("status") is not ("Cancelled" or "Unavailable"));
                    var popular = active.SelectMany(o => o["lines"]!.AsArray().OfType<JsonNode>())
                        .GroupBy(l => (l.S("item"), l.S("name")))
                        .Select(g => new JsonObject { ["name"] = g.Key.Item2, ["units"] = g.Sum(l => (int)l["qty"]!),
                            ["orders"] = g.Select(l => l.S("ord")).Distinct().Count() })
                        .OrderByDescending(g => (int)g["orders"]!).ThenByDescending(g => (int)g["units"]!);
                    form.SetRows(popular, ("name","Meal"), ("orders","Orders"), ("units","Units"));
                    break;
                default:
                    static JsonNode Entry(JsonNode t, string date, string type) => new JsonObject
                        { ["ord"] = t.S("ord"), ["date"] = t.S(date), ["type"] = type, ["method"] = t.S("method"), ["amount"] = t.S("amount") };
                    var entries = charges.Select(t => Entry(t,"paid","Payment"))
                        .Concat(refunds.Select(t => Entry(t,"refunded","Refund")))
                        .OrderByDescending(t => t.S("date"));
                    form.SetRows(entries, ("ord","Order"), ("date","Date"), ("type","Transaction"), ("method","Method"), ("amount","EGP"));
                    break;
            }
        }
        day.ValueChanged += (_, _) => Display();
        period.SelectedIndexChanged += (_, _) => Display();
        view.SelectedIndexChanged += (_, _) => Display();
        form.Command("Print report", () => Print(form, summary + Environment.NewLine + form.ExportText()));
        form.OnOpen(row =>
        {
            var id = view.Text == "Orders" ? row.S("id") : row.S("ord");
            if (id.Length != 0) Order(form, id);
        });
        Watch(form, Display);
        form.ShowDialog(owner);
    }
}
