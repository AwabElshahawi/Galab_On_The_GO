global using System.Text.Json.Nodes;
global using System.Text.Json;
global using static DBapplication.Session;
using Microsoft.Data.SqlClient;


namespace DBapplication;

internal static class Session
{
    internal static Controller Desktop {get;} = new Controller();
    internal static JsonNode State { get; private set; } = new JsonObject();

    private static long revision;
    private static bool polling;
    internal static void Fetch()
    {
        State = JsonSerializer.SerializeToNode(Desktop.GetDashboard())!;
        revision++;
    }

    internal static void Watch(Form form, Action display)
    {
        var timer = new System.Windows.Forms.Timer { Interval = 2000 };
        JsonNode? displayed = null;
        form.Shown += (_, _) =>
        {
            display();
            displayed = State;
            timer.Start();
        };
        form.Disposed += (_, _) => timer.Dispose();
        timer.Tick += async (_, _) =>
        {
            if (polling || form.IsDisposed || !form.Visible || !form.Enabled || Desktop.UserId == 0) return;
            var userId = Desktop.UserId;
            var startingRevision = revision;
            polling = true;
            try
            {
                var snapshot = await Task.Run(() =>
                    JsonSerializer.SerializeToNode(new Controller(userId).GetDashboard())!);
                if (form.IsDisposed || !form.Visible || !form.Enabled || Desktop.UserId != userId ||
                    revision != startingRevision) return;
                if (snapshot["user"] == null)
                {
                    Desktop.Logout();
                    form.Close();
                    return;
                }
                if (!JsonNode.DeepEquals(snapshot, displayed) || !JsonNode.DeepEquals(snapshot, State))
                {
                    State = snapshot;
                    displayed = snapshot;
                    display();
                }
            }
            catch (SqlException) { /* Retry on the next tick after a database interruption. */ }
            finally { polling = false; }
        };
    }
    internal static bool Perform(Action operation)
    {
        try { operation(); Fetch(); return true; }
        catch (SqlException ex)
        {
            string message=ex.Number switch
            {
                2601 or 2627 => "That name, email or transaction already exists.",
                547 => "Check remaining stock and the selected records.",
                _ => ex.Message
            };
            MessageBox.Show(message, "Galab");
            return false;
        }
        catch (Exception ex) { MessageBox.Show(ex.Message, "Galab"); return false; }
    }
    internal static string S(this JsonNode? row, string key) => row?[key]?.ToString() ?? "";
    internal static decimal Money(this JsonNode row, string key = "price") => row[key]!.GetValue<decimal>();
    internal static List<JsonNode> Rows(string key) => State[key]?.AsArray().OfType<JsonNode>().ToList() ?? [];
    internal sealed record Choice(JsonNode Row, string Text)
    {
        public override string ToString() => Text;
    }
    internal static JsonNode? Pick(ListControl field) => (field.SelectedItemValue() as Choice)?.Row;
    static object? SelectedItemValue(this ListControl field) => field is ComboBox c ? c.SelectedItem : ((ListBox)field).SelectedItem;
    internal static void Fill(ListControl field, IEnumerable<JsonNode> rows, Func<JsonNode, string> title)
    {
        var selected = Pick(field).S("id");
        var choices = rows.Select(r => new Choice(r, title(r))).ToList();
        field.DataSource = choices;
        if (selected.Length > 0)
        {
            var index = choices.FindIndex(c => c.Row.S("id") == selected);
            field.SelectedIndex = index >= 0 ? index : (choices.Count > 0 ? 0 : -1);
        }
    }
    internal static string Category(JsonNode meal) => Rows("categories").FirstOrDefault(c => c.S("id") == meal.S("category")).S("name");
    internal static string Ticket(JsonNode t) => $"#{t["id"]}  {t["name"]}  ·  {t["status"]}  ·  EGP {t["total"]}";
    internal static string Receipt(JsonNode? t)
    {
        if (t == null) return "No ticket selected.";
        var parts = t["lines"]!.AsArray().OfType<JsonNode>().Select(l =>
            $"{l["qty"]} × {l["name"]}   @ EGP {l["price"]}");
        return Ticket(t) + "\r\nPickup " + t["due"] + "\r\n\r\n" + string.Join("\r\n", parts) + "\r\n\r\n" +
            (t["approver"] != null ? "Refund approved" : t["paid"] != null ? "Paid • " + t["method"] :
                t.S("status") == "Collected" ? "Refunded" : "No active payment");
    }
    internal static void Bind(Form form, Button refresh, Button account, Button phone, Button logout, Action display)
    {
        Watch(form, display);
        refresh.Click += (_, _) => { if (Perform(() => { })) display(); };
        logout.Click += (_, _) => form.Close();
        phone.Click += async (_, _) => await PhoneSharing.PairPhone(form);
        account.Click += (_, _) => NativeViews.Password(form);
    }
}
