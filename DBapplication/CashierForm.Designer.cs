#nullable disable
namespace DBapplication
{
    partial class CashierForm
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
            refresh = new System.Windows.Forms.Button();
            more = new System.Windows.Forms.Button();
            phone = new System.Windows.Forms.Button();
            logout = new System.Windows.Forms.Button();
            ticketsLabel = new System.Windows.Forms.Label();
            tickets = new System.Windows.Forms.ListBox();
            detailsLabel = new System.Windows.Forms.Label();
            details = new System.Windows.Forms.TextBox();
            methodLabel = new System.Windows.Forms.Label();
            method = new System.Windows.Forms.ComboBox();
            pay = new System.Windows.Forms.Button();
            collect = new System.Windows.Forms.Button();
            refund = new System.Windows.Forms.Button();
            print = new System.Windows.Forms.Button();
            shift = new System.Windows.Forms.Button();
            SuspendLayout();
            // shift
            shift.Name = "shift";
            shift.Location = new System.Drawing.Point(24, 505);
            shift.Size = new System.Drawing.Size(173, 40);
            shift.BackColor = System.Drawing.Color.FromArgb(20,108,87);
            shift.ForeColor = System.Drawing.Color.FromArgb(255,255,255);
            shift.Font = new System.Drawing.Font("Segoe UI", 10F);
            shift.Text = "Daily summary";
            // heading
            heading.Name = "heading";
            heading.Location = new System.Drawing.Point(0, 0);
            heading.Size = new System.Drawing.Size(960, 66);
            heading.TabIndex = 0;
            heading.BackColor = System.Drawing.Color.FromArgb(14,65,56);
            heading.ForeColor = System.Drawing.Color.FromArgb(255,255,255);
            heading.Font = new System.Drawing.Font("Segoe UI", 21F, System.Drawing.FontStyle.Bold);
            heading.Text = "    Payment desk";
            heading.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // caption
            caption.Name = "caption";
            caption.Location = new System.Drawing.Point(0, 66);
            caption.Size = new System.Drawing.Size(960, 36);
            caption.TabIndex = 1;
            caption.BackColor = System.Drawing.Color.FromArgb(221,236,228);
            caption.ForeColor = System.Drawing.Color.FromArgb(14,65,56);
            caption.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
            caption.Text = "    CASHIER    /    Take payment before confirming pickup.";
            caption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // refresh
            refresh.Name = "refresh";
            refresh.Location = new System.Drawing.Point(520, 14);
            refresh.Size = new System.Drawing.Size(90, 40);
            refresh.TabIndex = 2;
            refresh.BackColor = System.Drawing.Color.FromArgb(20,108,87);
            refresh.ForeColor = System.Drawing.Color.FromArgb(255,255,255);
            refresh.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            refresh.Text = "Refresh";
            refresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            refresh.FlatAppearance.BorderSize = 0;
            refresh.UseVisualStyleBackColor = false;
            // more
            more.Name = "more";
            more.Location = new System.Drawing.Point(620, 14);
            more.Size = new System.Drawing.Size(92, 40);
            more.TabIndex = 3;
            more.BackColor = System.Drawing.Color.FromArgb(20,108,87);
            more.ForeColor = System.Drawing.Color.FromArgb(255,255,255);
            more.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            more.Text = "Account";
            more.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            more.FlatAppearance.BorderSize = 0;
            more.UseVisualStyleBackColor = false;
            // phone
            phone.Name = "phone";
            phone.Location = new System.Drawing.Point(722, 14);
            phone.Size = new System.Drawing.Size(94, 40);
            phone.TabIndex = 4;
            phone.BackColor = System.Drawing.Color.FromArgb(255,196,86);
            phone.ForeColor = System.Drawing.Color.FromArgb(14,65,56);
            phone.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            phone.Text = "Phones";
            phone.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            phone.FlatAppearance.BorderSize = 0;
            phone.UseVisualStyleBackColor = false;
            // logout
            logout.Name = "logout";
            logout.Location = new System.Drawing.Point(826, 14);
            logout.Size = new System.Drawing.Size(108, 40);
            logout.TabIndex = 5;
            logout.BackColor = System.Drawing.Color.FromArgb(20,108,87);
            logout.ForeColor = System.Drawing.Color.FromArgb(255,255,255);
            logout.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            logout.Text = "Sign out";
            logout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            logout.FlatAppearance.BorderSize = 0;
            logout.UseVisualStyleBackColor = false;
            // ticketsLabel
            ticketsLabel.Name = "ticketsLabel";
            ticketsLabel.Location = new System.Drawing.Point(24, 126);
            ticketsLabel.Size = new System.Drawing.Size(403, 26);
            ticketsLabel.TabIndex = 6;
            ticketsLabel.BackColor = System.Drawing.Color.FromArgb(247,247,241);
            ticketsLabel.ForeColor = System.Drawing.Color.FromArgb(80,102,94);
            ticketsLabel.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
            ticketsLabel.Text = "Orders";
            ticketsLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // tickets
            tickets.Name = "tickets";
            tickets.Location = new System.Drawing.Point(24, 154);
            tickets.Size = new System.Drawing.Size(403, 335);
            tickets.TabIndex = 7;
            tickets.BackColor = System.Drawing.Color.FromArgb(255,255,255);
            tickets.ForeColor = System.Drawing.Color.FromArgb(14,65,56);
            tickets.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular);
            tickets.IntegralHeight = false;
            // detailsLabel
            detailsLabel.Name = "detailsLabel";
            detailsLabel.Location = new System.Drawing.Point(450, 126);
            detailsLabel.Size = new System.Drawing.Size(484, 26);
            detailsLabel.TabIndex = 8;
            detailsLabel.BackColor = System.Drawing.Color.FromArgb(247,247,241);
            detailsLabel.ForeColor = System.Drawing.Color.FromArgb(80,102,94);
            detailsLabel.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
            detailsLabel.Text = "Ticket details";
            detailsLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // details
            details.Name = "details";
            details.Location = new System.Drawing.Point(450, 154);
            details.Size = new System.Drawing.Size(484, 335);
            details.TabIndex = 9;
            details.BackColor = System.Drawing.Color.FromArgb(255,255,255);
            details.ForeColor = System.Drawing.Color.FromArgb(14,65,56);
            details.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular);
            details.Multiline = true;
            details.ReadOnly = true;
            details.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            // methodLabel
            methodLabel.Name = "methodLabel";
            methodLabel.Location = new System.Drawing.Point(450, 490);
            methodLabel.Size = new System.Drawing.Size(200, 26);
            methodLabel.TabIndex = 10;
            methodLabel.BackColor = System.Drawing.Color.FromArgb(247,247,241);
            methodLabel.ForeColor = System.Drawing.Color.FromArgb(80,102,94);
            methodLabel.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
            methodLabel.Text = "Payment method";
            methodLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // method
            method.Name = "method";
            method.Location = new System.Drawing.Point(450, 518);
            method.Size = new System.Drawing.Size(200, 32);
            method.TabIndex = 11;
            method.BackColor = System.Drawing.Color.FromArgb(255,255,255);
            method.ForeColor = System.Drawing.Color.FromArgb(14,65,56);
            method.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular);
            method.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            // pay
            pay.Name = "pay";
            pay.Location = new System.Drawing.Point(24, 564);
            pay.Size = new System.Drawing.Size(218, 40);
            pay.TabIndex = 12;
            pay.BackColor = System.Drawing.Color.FromArgb(255,196,86);
            pay.ForeColor = System.Drawing.Color.FromArgb(14,65,56);
            pay.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            pay.Text = "Take payment";
            pay.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            pay.FlatAppearance.BorderSize = 0;
            pay.UseVisualStyleBackColor = false;
            // collect
            collect.Name = "collect";
            collect.Location = new System.Drawing.Point(255, 564);
            collect.Size = new System.Drawing.Size(218, 40);
            collect.TabIndex = 13;
            collect.BackColor = System.Drawing.Color.FromArgb(20,108,87);
            collect.ForeColor = System.Drawing.Color.FromArgb(255,255,255);
            collect.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            collect.Text = "Confirm pickup";
            collect.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            collect.FlatAppearance.BorderSize = 0;
            collect.UseVisualStyleBackColor = false;
            // refund
            refund.Name = "refund";
            refund.Location = new System.Drawing.Point(486, 564);
            refund.Size = new System.Drawing.Size(218, 40);
            refund.TabIndex = 14;
            refund.BackColor = System.Drawing.Color.FromArgb(20,108,87);
            refund.ForeColor = System.Drawing.Color.FromArgb(255,255,255);
            refund.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            refund.Text = "Issue refund";
            refund.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            refund.FlatAppearance.BorderSize = 0;
            refund.UseVisualStyleBackColor = false;
            // print
            print.Name = "print";
            print.Location = new System.Drawing.Point(717, 564);
            print.Size = new System.Drawing.Size(218, 40);
            print.TabIndex = 15;
            print.BackColor = System.Drawing.Color.FromArgb(20,108,87);
            print.ForeColor = System.Drawing.Color.FromArgb(255,255,255);
            print.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            print.Text = "Receipt";
            print.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            print.FlatAppearance.BorderSize = 0;
            print.UseVisualStyleBackColor = false;
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            AutoScroll = true;
            BackColor = System.Drawing.Color.FromArgb(247,247,241);
            ClientSize = new System.Drawing.Size(960, 630);
            Controls.Add(print);
            Controls.Add(refund);
            Controls.Add(collect);
            Controls.Add(pay);
            Controls.Add(method);
            Controls.Add(methodLabel);
            Controls.Add(details);
            Controls.Add(detailsLabel);
            Controls.Add(tickets);
            Controls.Add(ticketsLabel);
            Controls.Add(logout);
            Controls.Add(phone);
            Controls.Add(more);
            Controls.Add(refresh);
            Controls.Add(caption);
            Controls.Add(shift);
            Controls.Add(heading);
            Name = "CashierForm";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "Galab On-The-Go  |  Cashier";
            ResumeLayout(false);
            PerformLayout();
        }
        #endregion
        private System.Windows.Forms.Button shift;
            private System.Windows.Forms.Label heading;
            private System.Windows.Forms.Label caption;
            private System.Windows.Forms.Button refresh;
            private System.Windows.Forms.Button more;
            private System.Windows.Forms.Button phone;
            private System.Windows.Forms.Button logout;
            private System.Windows.Forms.Label ticketsLabel;
            private System.Windows.Forms.ListBox tickets;
            private System.Windows.Forms.Label detailsLabel;
            private System.Windows.Forms.TextBox details;
            private System.Windows.Forms.Label methodLabel;
            private System.Windows.Forms.ComboBox method;
            private System.Windows.Forms.Button pay;
            private System.Windows.Forms.Button collect;
            private System.Windows.Forms.Button refund;
            private System.Windows.Forms.Button print;
    }
}