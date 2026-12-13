#nullable disable
namespace DBapplication
{
    partial class OrdersForm
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code
        private void InitializeComponent()
        {
            heading = new System.Windows.Forms.Label();
            caption = new System.Windows.Forms.Label();
            ticketsLabel = new System.Windows.Forms.Label();
            tickets = new System.Windows.Forms.ListBox();
            detailsLabel = new System.Windows.Forms.Label();
            details = new System.Windows.Forms.TextBox();
            cancelOrder = new System.Windows.Forms.Button();
            review = new System.Windows.Forms.Button();
            close = new System.Windows.Forms.Button();
            SuspendLayout();
            // heading
            heading.Name = "heading";
            heading.Location = new System.Drawing.Point(0, 0);
            heading.Size = new System.Drawing.Size(960, 66);
            heading.TabIndex = 0;
            heading.BackColor = System.Drawing.Color.FromArgb(14,65,56);
            heading.ForeColor = System.Drawing.Color.FromArgb(255,255,255);
            heading.Font = new System.Drawing.Font("Segoe UI", 21F, System.Drawing.FontStyle.Bold);
            heading.Text = "    My orders";
            heading.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // caption
            caption.Name = "caption";
            caption.Location = new System.Drawing.Point(0, 66);
            caption.Size = new System.Drawing.Size(960, 36);
            caption.TabIndex = 1;
            caption.BackColor = System.Drawing.Color.FromArgb(221,236,228);
            caption.ForeColor = System.Drawing.Color.FromArgb(14,65,56);
            caption.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
            caption.Text = "    CUSTOMER    /    Track your pickup or cancel a new order.";
            caption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // ticketsLabel
            ticketsLabel.Name = "ticketsLabel";
            ticketsLabel.Location = new System.Drawing.Point(24, 126);
            ticketsLabel.Size = new System.Drawing.Size(403, 26);
            ticketsLabel.TabIndex = 2;
            ticketsLabel.BackColor = System.Drawing.Color.FromArgb(247,247,241);
            ticketsLabel.ForeColor = System.Drawing.Color.FromArgb(80,102,94);
            ticketsLabel.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
            ticketsLabel.Text = "Orders";
            ticketsLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // tickets
            tickets.Name = "tickets";
            tickets.Location = new System.Drawing.Point(24, 154);
            tickets.Size = new System.Drawing.Size(403, 335);
            tickets.TabIndex = 3;
            tickets.BackColor = System.Drawing.Color.FromArgb(255,255,255);
            tickets.ForeColor = System.Drawing.Color.FromArgb(14,65,56);
            tickets.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular);
            tickets.IntegralHeight = false;
            // detailsLabel
            detailsLabel.Name = "detailsLabel";
            detailsLabel.Location = new System.Drawing.Point(450, 126);
            detailsLabel.Size = new System.Drawing.Size(484, 26);
            detailsLabel.TabIndex = 4;
            detailsLabel.BackColor = System.Drawing.Color.FromArgb(247,247,241);
            detailsLabel.ForeColor = System.Drawing.Color.FromArgb(80,102,94);
            detailsLabel.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
            detailsLabel.Text = "Ticket details";
            detailsLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // details
            details.Name = "details";
            details.Location = new System.Drawing.Point(450, 154);
            details.Size = new System.Drawing.Size(484, 335);
            details.TabIndex = 5;
            details.BackColor = System.Drawing.Color.FromArgb(255,255,255);
            details.ForeColor = System.Drawing.Color.FromArgb(14,65,56);
            details.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular);
            details.Multiline = true;
            details.ReadOnly = true;
            details.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            // cancelOrder
            cancelOrder.Name = "cancelOrder";
            cancelOrder.Location = new System.Drawing.Point(24, 564);
            cancelOrder.Size = new System.Drawing.Size(218, 40);
            cancelOrder.TabIndex = 6;
            cancelOrder.BackColor = System.Drawing.Color.FromArgb(255,196,86);
            cancelOrder.ForeColor = System.Drawing.Color.FromArgb(14,65,56);
            cancelOrder.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            cancelOrder.Text = "Cancel order";
            cancelOrder.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            cancelOrder.FlatAppearance.BorderSize = 0;
            cancelOrder.UseVisualStyleBackColor = false;
            // review
            review.Name = "review";
            review.Location = new System.Drawing.Point(255, 564);
            review.Size = new System.Drawing.Size(218, 40);
            review.TabIndex = 7;
            review.BackColor = System.Drawing.Color.FromArgb(20,108,87);
            review.ForeColor = System.Drawing.Color.FromArgb(255,255,255);
            review.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            review.Text = "Rate a meal";
            review.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            review.FlatAppearance.BorderSize = 0;
            review.UseVisualStyleBackColor = false;
            // close
            close.Name = "close";
            close.Location = new System.Drawing.Point(486, 564);
            close.Size = new System.Drawing.Size(218, 40);
            close.TabIndex = 8;
            close.BackColor = System.Drawing.Color.FromArgb(20,108,87);
            close.ForeColor = System.Drawing.Color.FromArgb(255,255,255);
            close.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            close.Text = "Back";
            close.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            close.FlatAppearance.BorderSize = 0;
            close.UseVisualStyleBackColor = false;
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            AutoScroll = true;
            BackColor = System.Drawing.Color.FromArgb(247,247,241);
            ClientSize = new System.Drawing.Size(960, 630);
            Controls.Add(close);
            Controls.Add(review);
            Controls.Add(cancelOrder);
            Controls.Add(details);
            Controls.Add(detailsLabel);
            Controls.Add(tickets);
            Controls.Add(ticketsLabel);
            Controls.Add(caption);
            Controls.Add(heading);
            Name = "OrdersForm";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "Galab On-The-Go  |  Orders";
            ResumeLayout(false);
            PerformLayout();
        }
        #endregion
            private System.Windows.Forms.Label heading;
            private System.Windows.Forms.Label caption;
            private System.Windows.Forms.Label ticketsLabel;
            private System.Windows.Forms.ListBox tickets;
            private System.Windows.Forms.Label detailsLabel;
            private System.Windows.Forms.TextBox details;
            private System.Windows.Forms.Button cancelOrder;
            private System.Windows.Forms.Button review;
            private System.Windows.Forms.Button close;
    }
}