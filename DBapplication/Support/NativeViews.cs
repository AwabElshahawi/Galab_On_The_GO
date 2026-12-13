using System.Drawing.Printing;

namespace DBapplication;

internal static partial class NativeViews
{
    private static Controller Controller => Session.Desktop;

    internal static void Password(Form owner)
    {
        using var form = new ManagementForm("Change password");
        var current = form.Field("Current password", new TextBox { UseSystemPasswordChar = true });
        var next = form.Field("New password (8 or more characters)", new TextBox { UseSystemPasswordChar = true }, 220);
        var confirm = form.Field("Confirm password", new TextBox { UseSystemPasswordChar = true });
        form.AcceptButton = form.Command("Save password", () =>
        {
            if (next.Text != confirm.Text) { MessageBox.Show(form, "The new passwords do not match."); return; }
            if (Perform(() => Controller.ChangePassword(current.Text, next.Text))) form.Close();
        });
        form.ShowMessage("Your new password applies on Windows and on your phone.");
        form.ShowDialog(owner);
    }

    internal static void Order(Form owner, string id)
    {
        if (id.Length == 0) return;
        using var form = new ManagementForm("Order #" + id);
        void Display()
        {
            var order = Rows("orders").FirstOrDefault(o => o.S("id") == id);
            form.Text = order is null ? "Order #" + id : Ticket(order);
            form.SetRows((order?["lines"] as JsonArray)?.OfType<JsonNode>() ?? [],
                ("name","Meal"), ("qty","Quantity"), ("price","Unit EGP"));
            form.Status(order is null ? "Order unavailable." :
                Ticket(order) + "    |    Pickup " + order.S("due") +
                (order["paid"] is null ? "" : "    |    Paid by " + order.S("method")));
        }
        Display();
        Watch(form, Display);
        form.ShowDialog(owner);
    }

    internal static void Rate(Form owner, JsonNode order)
    {
        using var form = new ManagementForm("Rate a meal from order #" + order.S("id"));
        var meals = form.Field("Meal", new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList }, 235);
        var choices = order["lines"]!.AsArray().OfType<JsonNode>().DistinctBy(x => x.S("item"));
        Fill(meals, choices, x => x.S("name"));
        var stars = form.Field("Rating (1–5)", new NumericUpDown { Minimum = 1, Maximum = 5, Value = 5 }, 105);
        var comment = form.Field("Comment", new TextBox { MaxLength = 250 }, 240);
        form.Command("Save rating", () =>
        {
            if (Perform(() => Controller.RateMeal(Pick(meals).S("item"), (int)stars.Value, comment.Text)))
                form.Close();
        });
        form.ShowMessage("Select a meal you collected. Saving a new rating replaces your previous rating for that meal.");
        form.ShowDialog(owner);
    }

    internal static void Grid(Form owner, string title, string key, params (string, string)[] columns)
    {
        using var form = new ManagementForm(title);
        Watch(form, () => form.SetRows(Rows(key), columns));
        form.ShowDialog(owner);
    }

    internal static void Print(Form owner, string text)
    {
        using var document = new PrintDocument();
        using var font = new Font("Segoe UI", 10);
        var offset = 0;
        document.BeginPrint += (_, _) => offset = 0;
        document.PrintPage += (sender, page) =>
        {
            if (offset >= text.Length) { page.HasMorePages = false; return; }
            using var format = new StringFormat { FormatFlags = StringFormatFlags.LineLimit };
            var remaining = text[offset..];
            var bounds = (RectangleF)page.MarginBounds;
            page.Graphics!.MeasureString(remaining, font, bounds.Size, format, out int chars, out _);
            if (chars <= 0) { page.HasMorePages = false; return; }
            page.Graphics.DrawString(remaining[..chars], font, Brushes.Black, bounds, format);
            offset += chars;
            page.HasMorePages = offset < text.Length;
        };
        using var preview = new PrintPreviewDialog { Document = document, Width = 850, Height = 680 };
        preview.ShowDialog(owner);
    }
}
