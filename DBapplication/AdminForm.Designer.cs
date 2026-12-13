#nullable disable
namespace DBapplication
{
    partial class AdminForm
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
            salesTitle = new System.Windows.Forms.Label();
            sales = new System.Windows.Forms.Label();
            ordersTitle = new System.Windows.Forms.Label();
            orders = new System.Windows.Forms.Label();
            lowTitle = new System.Windows.Forms.Label();
            low = new System.Windows.Forms.Label();
            ticketsLabel = new System.Windows.Forms.Label();
            tickets = new System.Windows.Forms.ListBox();
            approve = new System.Windows.Forms.Button();
            menu = new System.Windows.Forms.Button();
            team = new System.Windows.Forms.Button();
            inventory = new System.Windows.Forms.Button();
            report = new System.Windows.Forms.Button();
            reviews = new System.Windows.Forms.Button();
            SuspendLayout();
            // heading
            heading.Name = "heading";
            heading.Location = new System.Drawing.Point(0, 0);
            heading.Size = new System.Drawing.Size(960, 66);
            heading.TabIndex = 0;
            heading.BackColor = System.Drawing.Color.FromArgb(14,65,56);
            heading.ForeColor = System.Drawing.Color.FromArgb(255,255,255);
            heading.Font = new System.Drawing.Font("Segoe UI", 21F, System.Drawing.FontStyle.Bold);
            heading.Text = "    Cafeteria overview";
            heading.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // caption
            caption.Name = "caption";
            caption.Location = new System.Drawing.Point(0, 66);
            caption.Size = new System.Drawing.Size(960, 36);
            caption.TabIndex = 1;
            caption.BackColor = System.Drawing.Color.FromArgb(221,236,228);
            caption.ForeColor = System.Drawing.Color.FromArgb(14,65,56);
            caption.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
            caption.Text = "    MANAGER    /    Today’s activity and team tools";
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
            // salesTitle
            salesTitle.Name = "salesTitle";
            salesTitle.Location = new System.Drawing.Point(24, 128);
            salesTitle.Size = new System.Drawing.Size(294, 37);
            salesTitle.TabIndex = 6;
            salesTitle.BackColor = System.Drawing.Color.FromArgb(255,255,255);
            salesTitle.ForeColor = System.Drawing.Color.FromArgb(80,102,94);
            salesTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular);
            salesTitle.Text = "   Net receipts";
            salesTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // sales
            sales.Name = "sales";
            sales.Location = new System.Drawing.Point(24, 165);
            sales.Size = new System.Drawing.Size(294, 57);
            sales.TabIndex = 7;
            sales.BackColor = System.Drawing.Color.FromArgb(255,255,255);
            sales.ForeColor = System.Drawing.Color.FromArgb(14,65,56);
            sales.Font = new System.Drawing.Font("Segoe UI", 19F, System.Drawing.FontStyle.Bold);
            sales.Text = "  0";
            sales.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // ordersTitle
            ordersTitle.Name = "ordersTitle";
            ordersTitle.Location = new System.Drawing.Point(333, 128);
            ordersTitle.Size = new System.Drawing.Size(294, 37);
            ordersTitle.TabIndex = 8;
            ordersTitle.BackColor = System.Drawing.Color.FromArgb(255,255,255);
            ordersTitle.ForeColor = System.Drawing.Color.FromArgb(80,102,94);
            ordersTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular);
            ordersTitle.Text = "   Orders today";
            ordersTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // orders
            orders.Name = "orders";
            orders.Location = new System.Drawing.Point(333, 165);
            orders.Size = new System.Drawing.Size(294, 57);
            orders.TabIndex = 9;
            orders.BackColor = System.Drawing.Color.FromArgb(255,255,255);
            orders.ForeColor = System.Drawing.Color.FromArgb(14,65,56);
            orders.Font = new System.Drawing.Font("Segoe UI", 19F, System.Drawing.FontStyle.Bold);
            orders.Text = "  0";
            orders.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // lowTitle
            lowTitle.Name = "lowTitle";
            lowTitle.Location = new System.Drawing.Point(642, 128);
            lowTitle.Size = new System.Drawing.Size(294, 37);
            lowTitle.TabIndex = 10;
            lowTitle.BackColor = System.Drawing.Color.FromArgb(255,255,255);
            lowTitle.ForeColor = System.Drawing.Color.FromArgb(80,102,94);
            lowTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular);
            lowTitle.Text = "   Low stock";
            lowTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // low
            low.Name = "low";
            low.Location = new System.Drawing.Point(642, 165);
            low.Size = new System.Drawing.Size(294, 57);
            low.TabIndex = 11;
            low.BackColor = System.Drawing.Color.FromArgb(255,255,255);
            low.ForeColor = System.Drawing.Color.FromArgb(14,65,56);
            low.Font = new System.Drawing.Font("Segoe UI", 19F, System.Drawing.FontStyle.Bold);
            low.Text = "  0";
            low.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // ticketsLabel
            ticketsLabel.Name = "ticketsLabel";
            ticketsLabel.Location = new System.Drawing.Point(24, 242);
            ticketsLabel.Size = new System.Drawing.Size(565, 26);
            ticketsLabel.TabIndex = 12;
            ticketsLabel.BackColor = System.Drawing.Color.FromArgb(247,247,241);
            ticketsLabel.ForeColor = System.Drawing.Color.FromArgb(80,102,94);
            ticketsLabel.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
            ticketsLabel.Text = "Orders and payments";
            ticketsLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // tickets
            tickets.Name = "tickets";
            tickets.Location = new System.Drawing.Point(24, 270);
            tickets.Size = new System.Drawing.Size(565, 264);
            tickets.TabIndex = 13;
            tickets.BackColor = System.Drawing.Color.FromArgb(255,255,255);
            tickets.ForeColor = System.Drawing.Color.FromArgb(14,65,56);
            tickets.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular);
            tickets.IntegralHeight = false;
            // approve
            approve.Name = "approve";
            approve.Location = new System.Drawing.Point(24, 555);
            approve.Size = new System.Drawing.Size(260, 40);
            approve.TabIndex = 14;
            approve.BackColor = System.Drawing.Color.FromArgb(255,196,86);
            approve.ForeColor = System.Drawing.Color.FromArgb(14,65,56);
            approve.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            approve.Text = "Authorize refund";
            approve.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            approve.FlatAppearance.BorderSize = 0;
            approve.UseVisualStyleBackColor = false;
            // menu
            menu.Name = "menu";
            menu.Location = new System.Drawing.Point(619, 270);
            menu.Size = new System.Drawing.Size(311, 40);
            menu.TabIndex = 15;
            menu.BackColor = System.Drawing.Color.FromArgb(20,108,87);
            menu.ForeColor = System.Drawing.Color.FromArgb(255,255,255);
            menu.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            menu.Text = "Menu and prices";
            menu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            menu.FlatAppearance.BorderSize = 0;
            menu.UseVisualStyleBackColor = false;
            // team
            team.Name = "team";
            team.Location = new System.Drawing.Point(619, 328);
            team.Size = new System.Drawing.Size(311, 40);
            team.TabIndex = 16;
            team.BackColor = System.Drawing.Color.FromArgb(20,108,87);
            team.ForeColor = System.Drawing.Color.FromArgb(255,255,255);
            team.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            team.Text = "Staff accounts";
            team.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            team.FlatAppearance.BorderSize = 0;
            team.UseVisualStyleBackColor = false;
            // inventory
            inventory.Name = "inventory";
            inventory.Location = new System.Drawing.Point(619, 386);
            inventory.Size = new System.Drawing.Size(311, 40);
            inventory.TabIndex = 17;
            inventory.BackColor = System.Drawing.Color.FromArgb(20,108,87);
            inventory.ForeColor = System.Drawing.Color.FromArgb(255,255,255);
            inventory.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            inventory.Text = "Stock and suppliers";
            inventory.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            inventory.FlatAppearance.BorderSize = 0;
            inventory.UseVisualStyleBackColor = false;
            // report
            report.Name = "report";
            report.Location = new System.Drawing.Point(619, 444);
            report.Size = new System.Drawing.Size(311, 40);
            report.TabIndex = 18;
            report.BackColor = System.Drawing.Color.FromArgb(20,108,87);
            report.ForeColor = System.Drawing.Color.FromArgb(255,255,255);
            report.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            report.Text = "Sales and expenses";
            report.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            report.FlatAppearance.BorderSize = 0;
            report.UseVisualStyleBackColor = false;
            // reviews
            reviews.Name = "reviews";
            reviews.Location = new System.Drawing.Point(619, 502);
            reviews.Size = new System.Drawing.Size(311, 40);
            reviews.TabIndex = 19;
            reviews.BackColor = System.Drawing.Color.FromArgb(20,108,87);
            reviews.ForeColor = System.Drawing.Color.FromArgb(255,255,255);
            reviews.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            reviews.Text = "Customer reviews";
            reviews.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            reviews.FlatAppearance.BorderSize = 0;
            reviews.UseVisualStyleBackColor = false;
            openOrder = new System.Windows.Forms.Button();
            openOrder.Name = "openOrder";
            openOrder.Text = "Open order";
            openOrder.Location = new System.Drawing.Point(270, 555);
            openOrder.Size = new System.Drawing.Size(210, 40);
            openOrder.BackColor = System.Drawing.Color.FromArgb(20,108,87);
            openOrder.ForeColor = System.Drawing.Color.White;
            openOrder.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            openOrder.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            openOrder.UseVisualStyleBackColor = false;
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            AutoScroll = true;
            BackColor = System.Drawing.Color.FromArgb(247,247,241);
            ClientSize = new System.Drawing.Size(960, 630);
            Controls.Add(openOrder);
            Controls.Add(reviews);
            Controls.Add(report);
            Controls.Add(inventory);
            Controls.Add(team);
            Controls.Add(menu);
            Controls.Add(approve);
            Controls.Add(tickets);
            Controls.Add(ticketsLabel);
            Controls.Add(low);
            Controls.Add(lowTitle);
            Controls.Add(orders);
            Controls.Add(ordersTitle);
            Controls.Add(sales);
            Controls.Add(salesTitle);
            Controls.Add(logout);
            Controls.Add(phone);
            Controls.Add(more);
            Controls.Add(refresh);
            Controls.Add(caption);
            Controls.Add(heading);
            Name = "AdminForm";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "Galab On-The-Go  |  Admin";
            ResumeLayout(false);
            PerformLayout();
        }
        #endregion
        private System.Windows.Forms.Button openOrder;
            private System.Windows.Forms.Label heading;
            private System.Windows.Forms.Label caption;
            private System.Windows.Forms.Button refresh;
            private System.Windows.Forms.Button more;
            private System.Windows.Forms.Button phone;
            private System.Windows.Forms.Button logout;
            private System.Windows.Forms.Label salesTitle;
            private System.Windows.Forms.Label sales;
            private System.Windows.Forms.Label ordersTitle;
            private System.Windows.Forms.Label orders;
            private System.Windows.Forms.Label lowTitle;
            private System.Windows.Forms.Label low;
            private System.Windows.Forms.Label ticketsLabel;
            private System.Windows.Forms.ListBox tickets;
            private System.Windows.Forms.Button approve;
            private System.Windows.Forms.Button menu;
            private System.Windows.Forms.Button team;
            private System.Windows.Forms.Button inventory;
            private System.Windows.Forms.Button report;
            private System.Windows.Forms.Button reviews;
    }
}