namespace DBapplication;

partial class QuantityForm
{
    private Label heading;
    private Label quantityLabel;
    private Label amount;
    private NumericUpDown quantity;
    private Button add;
    private Button cancel;

    private void InitializeComponent()
    {
        heading = new Label();
        quantityLabel = new Label();
        amount = new Label();
        quantity = new NumericUpDown();
        add = new Button();
        cancel = new Button();
        SuspendLayout();
        heading.SetBounds(16, 16, 425, 44);
        heading.Text = "Choose quantity";
        heading.Font = new Font("Segoe UI", 15, FontStyle.Bold);
        quantityLabel.SetBounds(16, 72, 190, 25);
        quantityLabel.Text = "Number of portions";
        quantity.SetBounds(212, 72, 85, 30);
        quantity.Minimum = 1;
        quantity.Maximum = 99;
        quantity.Value = 1;
        amount.SetBounds(16, 115, 385, 32);
        amount.Text = "Total EGP";
        add.SetBounds(212, 159, 150, 35);
        add.Text = "Add to bag";
        add.BackColor = Color.FromArgb(255, 196, 86);
        cancel.SetBounds(88, 159, 110, 35);
        cancel.Text = "Back";
        cancel.DialogResult = DialogResult.Cancel;
        Controls.AddRange(new Control[] { heading, quantityLabel, quantity, amount, add, cancel });
        AcceptButton = add;
        CancelButton = cancel;
        ClientSize = new Size(455, 216);
        BackColor = Color.FromArgb(247, 247, 241);
        StartPosition = FormStartPosition.CenterParent;
        Text = "Add meal";
        ResumeLayout(false);
    }
}
