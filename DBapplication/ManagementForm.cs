namespace DBapplication;

public partial class ManagementForm : Form
{
    public ManagementForm() => InitializeComponent();

    internal ManagementForm(string heading) : this() => Text = title.Text = heading;

    internal T Field<T>(string label, T control, int width = 180) where T : Control
    {
        var box = new FlowLayoutPanel
        {
            FlowDirection = FlowDirection.TopDown, WrapContents = false, Width = width + 8,
            AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink
        };
        if (label.Length > 0) box.Controls.Add(new Label { Text = label, AutoSize = true });
        control.Width = width;
        box.Controls.Add(control);
        fields.Controls.Add(box);
        return control;
    }

    internal Button Command(string label, Action click)
    {
        var button = Field("", new Button { Text = label, Height = 36,
            BackColor = Color.FromArgb(255,196,86), ForeColor = Color.FromArgb(14,65,56) }, 140);
        button.Click += (_, _) => click();
        return button;
    }

    internal void SetRows(IEnumerable<JsonNode> source, params (string Key, string Caption)[] columns)
    {
        var first = records.FirstDisplayedScrollingRowIndex;
        var selected = Selected?.ToJsonString();
        records.SuspendLayout();
        if (records.Columns.Count != columns.Length ||
            columns.Where((c, i) => records.Columns[i].Name != c.Key || records.Columns[i].HeaderText != c.Caption).Any())
        {
            records.Columns.Clear();
            foreach (var column in columns) records.Columns.Add(column.Key, column.Caption);
        }
        records.Rows.Clear();
        foreach (var row in source)
        {
            var index = records.Rows.Add(columns.Select(c => (object)row.S(c.Key)).ToArray());
            records.Rows[index].Tag = row;
            if (row.ToJsonString() == selected) records.CurrentCell = records.Rows[index].Cells[0];
        }
        if (first >= 0 && first < records.RowCount) records.FirstDisplayedScrollingRowIndex = first;
        records.ResumeLayout();
    }

    internal JsonNode? Selected => records.CurrentRow?.Tag as JsonNode;
    internal void OnOpen(Action<JsonNode> open) => records.CellDoubleClick += (_, e) =>
    {
        if (e.RowIndex >= 0 && records.Rows[e.RowIndex].Tag is JsonNode row) open(row);
    };

    internal void ShowMessage(string message)
    {
        records.Hide();
        var description = new TextBox
        {
            Dock = DockStyle.Fill, Multiline = true, ReadOnly = true, ScrollBars = ScrollBars.Vertical,
            BackColor = Color.White, Font = new Font("Segoe UI", 12), Text = message
        };
        layout.Controls.Remove(records);
        layout.Controls.Add(description, 0, 2);
    }

    internal void Status(string message)
    {
        title.Text = message;
        if (title.Font.Size != 12) title.Font = new Font("Segoe UI", 12, FontStyle.Bold);
    }

    internal string ExportText()
    {
        var lines = records.Rows.Cast<DataGridViewRow>()
            .Select(r => string.Join("   |   ", r.Cells.Cast<DataGridViewCell>().Select(c => c.Value?.ToString())));
        var heading = string.Join("   |   ", records.Columns.Cast<DataGridViewColumn>().Select(c => c.HeaderText));
        return Text + Environment.NewLine + heading + Environment.NewLine + string.Join(Environment.NewLine, lines);
    }
}
