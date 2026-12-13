using System.Text.Json.Nodes;
using Galab;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Hosting;
using Microsoft.Maui.Graphics;
using Microsoft.Maui.Hosting;

namespace Galab.Mobile;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp() =>
        MauiApp.CreateBuilder().UseMauiApp<GalabApp>().Build();
}

public sealed class GalabApp : Application
{
    public GalabApp() => MainPage = new PhonePage();
}

public sealed class PhonePage : ContentPage
{
    static readonly Color Green = Color.FromArgb("#0E4138");
    static readonly Color Teal = Color.FromArgb("#146C57");
    static readonly Color Gold = Color.FromArgb("#FFC456");
    static readonly Color Paper = Color.FromArgb("#F7F7F1");
    readonly Bag bag = new();
    Cafeteria api = new();
    VerticalStackLayout body = null!;
    ScrollView scroll = null!;
    Label notice = null!;
    JsonNode? data;
    string? category;
    string query = "";
    string screen = "";
    bool busy;
    Action? redrawMenu;

    public PhonePage()
    {
        Pair();
        var timer = Dispatcher.CreateTimer();
        timer.Interval = TimeSpan.FromSeconds(2);
        timer.Tick += async (_, _) => await UpdateScreen();
        Appearing += (_, _) => timer.Start();
        Disappearing += (_, _) => timer.Stop();
    }

    void Layout(string name, string title, Action? back = null)
    {
        screen = name;
        redrawMenu = null;
        BackgroundColor = Paper;
        body = new VerticalStackLayout { Padding = 16, Spacing = 9 };
        notice = new Label { TextColor = Color.FromArgb("#A73323") };
        scroll = new ScrollView { Content = body };
        Content = scroll;
        body.Children.Add(new Label { Text = title, BackgroundColor = Green, TextColor = Colors.White,
            Padding = new Thickness(12, 16), FontSize = 23, FontAttributes = FontAttributes.Bold });
        if (back != null) Button("Back", back);
        body.Children.Add(notice);
    }

    void Text(string value) => body.Children.Add(new Label { Text = value, TextColor = Green, FontSize = 16 });
    T Add<T>(T control) where T : View { body.Children.Add(control); return control; }

    void Button(string title, Action click, bool primary = false)
    {
        var button = Add(new Button { Text = title, BackgroundColor = primary ? Gold : Teal,
            TextColor = primary ? Green : Colors.White, CornerRadius = 3 });
        button.Clicked += (_, _) => { if (!busy) click(); };
    }

    Entry Field(string prompt, bool password = false) =>
        Add(new Entry { Placeholder = prompt, IsPassword = password, TextColor = Green,
            PlaceholderColor = Teal, BackgroundColor = Colors.White });

    async Task Run(Func<Task> action)
    {
        if (busy) return;
        busy = true;
        notice.Text = "";
        try { await action(); }
        catch (Exception error) { notice.Text = error.Message; }
        finally { busy = false; }
    }

    void Pair()
    {
        api.Dispose();
        api = new Cafeteria();
        data = null;
        bag.Items.Clear();
        category = null;
        query = "";
        Layout("pair", "Galab On-The-Go");
        Text("On Windows, open Phones and copy the full sharing link. Use the same trusted Wi-Fi on both devices.");
        var address = Field("Paste the Phones link");
        address.Keyboard = Keyboard.Url;
        Button("Connect", async () => await Run(async () =>
        {
            await api.Pair(address.Text ?? "");
            Login();
        }), true);
    }

    void Login(bool register = false)
    {
        Layout("login", register ? "Create customer account" : "Sign in", Pair);
        var name = register ? Field("Full name") : null;
        var email = Field(register ? "Email address" : "Username or email");
        var password = Field("Password", true);
        Button(register ? "Create account" : "Sign in", async () => await Run(async () =>
        {
            await api.Send(("action", register ? "register" : "login"), ("name", name?.Text ?? ""),
                ("email", email.Text ?? ""), ("password", password.Text ?? ""));
            await Load();
            if (S(data?["user"], "role") != "Customer")
            {
                await api.Send(("action", "logout"));
                throw new InvalidOperationException("Sign in with a customer account. Staff use Windows.");
            }
            Menu();
        }), true);
        Button(register ? "Back to sign in" : "Create customer account", () => Login(!register));
    }

    async Task Load() => data = await api.Send();
    static string S(JsonNode? row, string key) => row?[key]?.ToString() ?? "";
    static int RowId(JsonNode row) => (int)row["id"]!;
    static decimal Price(JsonNode row) => (decimal)row["price"]!;
    IEnumerable<JsonNode> Rows(string key) => data?[key]?.AsArray().OfType<JsonNode>() ?? [];
    string Group(JsonNode row) => S(Rows("categories").FirstOrDefault(x => S(x, "id") == S(row, "category")), "name");
    string Shelf(JsonNode row) => S(row, "name") is "Shamy Fries Sandwich" or "Syrian Fries Sandwich"
        ? "Fries Sandwiches" : Group(row);

    void Menu()
    {
        Layout("menu", "Campus menu");
        Button($"Your bag · EGP {bag.Total:0.##}", ShoppingBag, true);
        Button("My orders", async () => await Run(async () => { await Load(); Orders(); }));
        Button("Account", Account);
        Button("Change connection", Pair);
        var groups = Rows("menu").Select(Shelf).Distinct().OrderBy(x => x).Prepend("All categories").ToList();
        var group = Add(new Picker { Title = "Category", ItemsSource = groups });
        group.SelectedIndex = Math.Max(0, groups.IndexOf(category ?? ""));
        var search = Field("Search meals");
        search.Text = query;
        var meals = Add(new VerticalStackLayout { Spacing = 6 });
        void Filter()
        {
            meals.Children.Clear();
            category = group.SelectedIndex <= 0 ? null : group.SelectedItem?.ToString();
            query = search.Text ?? "";
            foreach (var meal in Rows("menu").Where(m => (category == null || Shelf(m) == category) &&
                (S(m, "name") + " " + S(m, "description")).Contains(query.Trim(), StringComparison.OrdinalIgnoreCase))
                .OrderBy(m => S(m, "name")))
            {
                var portions = S(meal, "portions");
                var label = new Button { Text = $"{S(meal,"name")} · EGP {Price(meal):0.##}" +
                    (portions == "0" ? " · Out of stock" : portions.Length > 0 ? $" · {portions} available" : ""),
                    BackgroundColor = Colors.White, TextColor = Green, IsEnabled = portions != "0" };
                label.Clicked += (_, _) => { if (!busy) Customize(meal); };
                meals.Children.Add(label);
            }
        }
        group.SelectedIndexChanged += (_, _) => Filter();
        search.TextChanged += (_, _) => Filter();
        Filter();
        redrawMenu = Filter;
    }

    void Customize(JsonNode item)
    {
        string name = S(item, "name");
        decimal price = Price(item);
        Layout("quantity", name, Menu);
        Text(S(item, "description"));
        Text($"EGP {price:0.00} per portion");
        var quantity = Add(new Stepper { Minimum = 1, Maximum = 99, Value = 1, Increment = 1 });
        var total = Add(new Label { TextColor = Green, FontSize = 17 });
        void Update() => total.Text = $"{quantity.Value:0} portions · EGP {(decimal)quantity.Value * price:0.##}";
        quantity.ValueChanged += (_, _) => Update();
        Update();
        Button("Add to bag", () =>
        {
            bag.Items.Add(new Line(name, RowId(item), (int)quantity.Value, price));
            Menu();
        }, true);
    }

    void ShoppingBag()
    {
        Layout("bag", "Your bag", Menu);
        for (int i = 0; i < bag.Items.Count; i++)
        {
            int index = i;
            var line = bag.Items[index];
            Text($"{line.Name}   ·   {line.Qty} × EGP {line.Price:0.##}");
            var quantity = Add(new Stepper { Minimum = 1, Maximum = 99, Value = line.Qty, Increment = 1 });
            quantity.ValueChanged += (_, e) =>
            {
                bag.Items[index] = line with { Qty = (int)e.NewValue };
                ShoppingBag();
            };
            Button("Remove " + line.Name, () => { bag.Items.RemoveAt(index); ShoppingBag(); });
        }
        if (bag.Items.Count == 0) { Text("Your bag is empty."); return; }
        Text($"Total EGP {bag.Total:0.##}");
        Text("Pickup date and time");
        var date = Add(new DatePicker { Date = bag.Due.Date, MinimumDate = DateTime.Today, MaximumDate = DateTime.Today.AddDays(2) });
        var time = Add(new TimePicker { Time = bag.Due.TimeOfDay });
        date.DateSelected += (_, _) => bag.Due = date.Date + time.Time;
        time.PropertyChanged += (_, e) => { if(e.PropertyName == "Time") bag.Due = date.Date + time.Time; };
        Button("Place order", async () => await Run(async () =>
        {
            bag.Due = date.Date + time.Time;
            var ticket = await bag.Checkout(api);
            try { await Load(); Orders(); }
            catch (Exception) { ShoppingBag(); }
            notice.Text = $"Order #{ticket} placed.";
        }), true);
    }

    void Orders()
    {
        Layout("orders", "My orders", Menu);
        if (!Rows("orders").Any()) Text("Your orders will appear here.");
        foreach (var order in Rows("orders").OrderByDescending(RowId))
        {
            Text($"#{RowId(order)} · {S(order,"status")} · EGP {S(order,"total")} · Pickup {S(order,"due")}");
            foreach (var line in order["lines"]!.AsArray().OfType<JsonNode>())
            {
                Text($"{S(line,"qty")} × {S(line,"name")} · EGP {S(line,"price")} each");
                if (S(order, "status") == "Collected") Button("Rate " + S(line,"name"), () => Rating(line));
            }
            if (S(order,"status") == "New") Button("Cancel order #" + RowId(order), async () => await Run(async () =>
            {
                await api.Send(("action","cancel"), ("id", S(order,"id")));
                await Load();
                Orders();
            }));
        }
    }

    async Task UpdateScreen()
    {
        if (screen is not ("orders" or "menu") || busy || data?["user"] is null) return;
        string key = screen == "orders" ? "orders" : "menu";
        var previous = data[key];
        var oldCategories = data["categories"];
        var content = scroll;
        busy = true;
        try
        {
            var fresh = await api.Send();
            if (!ReferenceEquals(content, scroll)) return;
            data = fresh;
            if (fresh["user"] is null) { Login(); notice.Text = "Please sign in again."; return; }
            if (key == "menu")
            {
                if (!JsonNode.DeepEquals(oldCategories, fresh["categories"])) Menu();
                else if (!JsonNode.DeepEquals(previous, fresh[key])) redrawMenu?.Invoke();
                return;
            }
            if (JsonNode.DeepEquals(previous, fresh[key])) return;
            var position = scroll.ScrollY;
            Orders();
            await scroll.ScrollToAsync(0, position, false);
        }
        catch (Exception) { /* Keep displayed orders and retry while the page is open. */ }
        finally { busy = false; }
    }

    void Rating(JsonNode line)
    {
        Layout("rating", "Rate " + S(line,"name"), Orders);
        var stars = Add(new Picker { Title = "Rating", ItemsSource = new[] { "1", "2", "3", "4", "5" }, SelectedIndex = 4 });
        var comment = Field("Comment");
        comment.MaxLength = 250;
        Button("Save rating", async () => await Run(async () =>
        {
            await api.Send(("action","rate"), ("id", S(line,"item")), ("rating", (string)stars.SelectedItem), ("comment", comment.Text ?? ""));
            Orders();
            notice.Text = "Rating saved.";
        }), true);
    }

    void Account()
    {
        Layout("account", "Account", Menu);
        var old = Field("Current password", true);
        var replacement = Field("New password", true);
        Button("Change password", async () => await Run(async () =>
        {
            await api.Send(("action","password"), ("old", old.Text ?? ""), ("password", replacement.Text ?? ""));
            old.Text = replacement.Text = "";
            notice.Text = "Password saved.";
        }), true);
        Button("Sign out", async () => await Run(async () => { await api.Send(("action","logout")); Pair(); }));
    }
}
