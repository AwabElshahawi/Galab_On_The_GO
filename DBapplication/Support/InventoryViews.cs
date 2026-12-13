namespace DBapplication;

internal static partial class NativeViews
{
    internal static void Categories(Form owner) =>
        EditList(owner, "Food categories", "categories", "Category name", null, null,
            (id, name, _, _) => Controller.SaveCategory(id, name), ("name","Category"));

    internal static void Suppliers(Form owner) =>
        EditList(owner, "Suppliers", "vendors", "Supplier name", ("contact","Contact"), null,
            (id, name, contact, _) => Controller.SaveSupplier(id, name, contact), ("name","Supplier"), ("contact","Contact"));

    internal static void Ingredients(Form owner) =>
        EditList(owner, "Ingredients and low-stock levels", "stock", "Ingredient name", ("unit","Unit"), ("minimum","Minimum"),
            (id, name, unit, minimum) => Controller.SaveIngredient(id, name, unit, minimum),
            ("name","Ingredient"), ("stock","On hand"), ("unit","Unit"), ("minimum","Minimum"));

    private static void EditList(Form owner, string title, string key, string nameLabel,
        (string Key, string Label)? second, (string Key, string Label)? third,
        Action<string, string, string, string> save, params (string, string)[] columns)
    {
        using var form = new ManagementForm(title);
        var name = form.Field(nameLabel, new TextBox { MaxLength = 250 });
        var extra = second is { } secondField ? form.Field(secondField.Label, new TextBox { MaxLength = 250 }) : null;
        var final = third is { } thirdField ? form.Field(thirdField.Label, new TextBox { MaxLength = 250 }, 100) : null;
        string selected = "";
        void Load(JsonNode? row)
        {
            selected = row.S("id");
            name.Text = row.S("name");
            if (extra != null) extra.Text = row.S(second!.Value.Key);
            if (final != null) final.Text = row?.S(third!.Value.Key) ?? "0";
            form.Status(row == null ? title + " • New entry" : title + " • Editing " + name.Text);
            name.Focus();
        }
        form.Command("Edit selected", () => { if (form.Selected is { } row) Load(row); });
        form.Command("New", () => Load(null));
        void Display() => form.SetRows(Rows(key), columns);
        form.Command("Save", () =>
        {
            if (Perform(() => save(selected, name.Text, extra?.Text ?? "", final?.Text ?? "")))
            { Display(); Load(null); }
        });
        form.OnOpen(Load);
        Load(null);
        Watch(form, Display);
        form.ShowDialog(owner);
    }

    internal static void Recipes(Form owner)
    {
        using var form = new ManagementForm("Meal recipes");
        var meal = form.Field("Menu item", new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList }, 220);
        var ingredient = form.Field("Ingredient", new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList }, 220);
        var qty = form.Field("Units per portion (0 removes)", new NumericUpDown { Maximum = 1_000_000, Value = 1 }, 170);
        void Display() => form.SetRows(Rows("recipes").Where(r => r.S("item") == Pick(meal).S("id")),
            ("meal","Menu item"), ("material","Ingredient"), ("qty","Units per portion"));
        Fill(meal, Rows("menu").OrderBy(x => x.S("name")), x => x.S("name"));
        Fill(ingredient, Rows("stock").OrderBy(x => x.S("name")), x => $"{x.S("name")} ({x.S("unit")})");
        meal.SelectedIndexChanged += (_, _) => Display();
        form.OnOpen(r =>
        {
            var choices = (List<Choice>)ingredient.DataSource!;
            ingredient.SelectedIndex = choices.FindIndex(c => c.Row.S("id") == r.S("ingredient"));
            qty.Value = Math.Clamp((int)(r["qty"] ?? 0), 0, (int)qty.Maximum);
        });
        form.Command("Save recipe", () =>
        {
            if (Perform(() => Controller.SaveRecipe(Pick(meal).S("id"), Pick(ingredient).S("id"), qty.Value.ToString("0"))))
                Display();
        });
        Watch(form, Display);
        form.ShowDialog(owner);
    }

    internal static void Purchases(Form owner)
    {
        using var form = new ManagementForm("Purchases and suppliers");
        void Display() => form.SetRows(Rows("expenses"), ("id","Purchase #"), ("received","Received"),
            ("supplier","Supplier"), ("total","Total EGP"));
        void Open(JsonNode purchase)
        {
            using var detail = new ManagementForm("Purchase #" + purchase.S("id"));
            detail.SetRows(Rows("purchaseItems").Where(i => i.S("batch") == purchase.S("id")),
                ("ingredient","Ingredient"), ("qty","Quantity"), ("unit","Unit"), ("cost","Unit cost EGP"));
            detail.ShowDialog(form);
        }
        form.OnOpen(Open);
        form.Command("Open purchase", () => { if (form.Selected is { } row) Open(row); });
        Watch(form, Display);
        form.ShowDialog(owner);
    }
}
