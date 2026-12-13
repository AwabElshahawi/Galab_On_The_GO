namespace DBapplication;
public partial class MenuEditorForm : Form
{
    private readonly Controller controller = Session.Desktop;

    public MenuEditorForm()
    {
        InitializeComponent();
        close.Click += (_, _) => Close();
        CancelButton = close;
        categoriesButton.Click += (_, _) => { NativeViews.Categories(this); Reload(); };
        Shown += (_, _) => Reload();
        meals.SelectedIndexChanged += (_, _) =>
        {
            var m = Pick(meals);
            meal.Text = m.S("name"); description.Text = m.S("description"); price.Text = m.S("price");
            if (m != null) category.Text = Category(m);
        };
        reset.Click += (_, _) => { meals.SelectedIndex = -1; meal.Focus(); };
        hide.Click += (_, _) => { if (Pick(meals) != null && Perform(() => controller.ToggleMeal(Pick(meals).S("id")))) Reload(); };
        save.Click += (_, _) => { if (Perform(() => controller.SaveMeal(Pick(meals).S("id"),meal.Text,Pick(category).S("id"),description.Text,price.Text))) Reload(); };
    }
    void Reload()
    {
        Fill(category, Rows("categories"), x => x.S("name"));
        Fill(meals, Rows("menu"), x => x.S("name") + "  ·  " + x["price"] + (x.S("available") == "0" ? "  (hidden)" : ""));
    }
}
