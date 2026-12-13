namespace DBapplication;

partial class ManagementForm
{
    private Label title;
    private FlowLayoutPanel fields;
    private DataGridView records;
    private Button back;
    private TableLayoutPanel layout;

    private void InitializeComponent()
    {
        title = new Label();
        fields = new FlowLayoutPanel();
        records = new DataGridView();
        back = new Button();
        layout = new TableLayoutPanel();
        SuspendLayout();
        layout.Dock = DockStyle.Fill;
        layout.Padding = new Padding(16);
        layout.ColumnCount = 1;
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        layout.RowCount = 4;
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 54));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 52));
        BackColor = Color.FromArgb(247, 247, 241);
        title.Dock = DockStyle.Fill;
        title.BackColor = Color.FromArgb(14, 65, 56);
        title.ForeColor = Color.White;
        title.Text = "Galab On-The-Go";
        title.TextAlign = ContentAlignment.MiddleLeft;
        title.Padding = new Padding(10, 0, 0, 0);
        title.Font = new Font("Segoe UI", 18, FontStyle.Bold);
        fields.Dock = DockStyle.Top;
        fields.AutoSize = true;
        fields.WrapContents = true;
        records.Dock = DockStyle.Fill;
        records.BackgroundColor = Color.White;
        records.ReadOnly = true;
        records.AllowUserToAddRows = false;
        records.AllowUserToDeleteRows = false;
        records.MultiSelect = false;
        records.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        records.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        records.RowHeadersVisible = false;
        back.Text = "Back";
        back.DialogResult = DialogResult.Cancel;
        back.Anchor = AnchorStyles.Right;
        back.Size = new Size(140, 38);
        back.BackColor = Color.FromArgb(20, 108, 87);
        back.ForeColor = Color.White;
        back.FlatStyle = FlatStyle.Flat;
        layout.Controls.Add(title, 0, 0);
        layout.Controls.Add(fields, 0, 1);
        layout.Controls.Add(records, 0, 2);
        layout.Controls.Add(back, 0, 3);
        Controls.Add(layout);
        CancelButton = back;
        ClientSize = new Size(1000, 650);
        MinimumSize = new Size(680, 490);
        StartPosition = FormStartPosition.CenterParent;
        AutoScaleMode = AutoScaleMode.Font;
        ResumeLayout();
    }
}
