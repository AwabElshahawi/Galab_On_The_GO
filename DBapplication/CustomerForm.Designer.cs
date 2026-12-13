#nullable disable
namespace DBapplication
{
    partial class CustomerForm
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
            sectionLabel = new System.Windows.Forms.Label();
            section = new System.Windows.Forms.ListBox();
            searchLabel = new System.Windows.Forms.Label();
            search = new System.Windows.Forms.TextBox();
            mealsLabel = new System.Windows.Forms.Label();
            meals = new System.Windows.Forms.ListBox();
            choose = new System.Windows.Forms.Button();
            history = new System.Windows.Forms.Button();
            basketLabel = new System.Windows.Forms.Label();
            basket = new System.Windows.Forms.ListBox();
            remove = new System.Windows.Forms.Button();
            clear = new System.Windows.Forms.Button();
            pickupLabel = new System.Windows.Forms.Label();
            pickup = new System.Windows.Forms.DateTimePicker();
            total = new System.Windows.Forms.Label();
            checkout = new System.Windows.Forms.Button();
            decrease = new System.Windows.Forms.Button();
            increase = new System.Windows.Forms.Button();
            SuspendLayout();
            // decrease
            decrease.Name = "decrease";
            decrease.Location = new System.Drawing.Point(792, 350);
            decrease.Size = new System.Drawing.Size(65, 40);
            decrease.BackColor = System.Drawing.Color.FromArgb(20,108,87);
            decrease.ForeColor = System.Drawing.Color.FromArgb(255,255,255);
            decrease.Font = new System.Drawing.Font("Segoe UI", 10F);
            decrease.Text = "- 1";
            // increase
            increase.Name = "increase";
            increase.Location = new System.Drawing.Point(866, 350);
            increase.Size = new System.Drawing.Size(68, 40);
            increase.BackColor = System.Drawing.Color.FromArgb(20,108,87);
            increase.ForeColor = System.Drawing.Color.FromArgb(255,255,255);
            increase.Font = new System.Drawing.Font("Segoe UI", 10F);
            increase.Text = "+ 1";
            // heading
            heading.Name = "heading";
            heading.Location = new System.Drawing.Point(0, 0);
            heading.Size = new System.Drawing.Size(960, 66);
            heading.TabIndex = 0;
            heading.BackColor = System.Drawing.Color.FromArgb(14,65,56);
            heading.ForeColor = System.Drawing.Color.FromArgb(255,255,255);
            heading.Font = new System.Drawing.Font("Segoe UI", 21F, System.Drawing.FontStyle.Bold);
            heading.Text = "    Campus menu";
            heading.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // caption
            caption.Name = "caption";
            caption.Location = new System.Drawing.Point(0, 66);
            caption.Size = new System.Drawing.Size(960, 36);
            caption.TabIndex = 1;
            caption.BackColor = System.Drawing.Color.FromArgb(221,236,228);
            caption.ForeColor = System.Drawing.Color.FromArgb(14,65,56);
            caption.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
            caption.Text = "    CUSTOMER    /    Choose a meal and review your pickup time.";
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
            // sectionLabel
            sectionLabel.Name = "sectionLabel";
            sectionLabel.Location = new System.Drawing.Point(24, 121);
            sectionLabel.Size = new System.Drawing.Size(173, 26);
            sectionLabel.TabIndex = 6;
            sectionLabel.BackColor = System.Drawing.Color.FromArgb(247,247,241);
            sectionLabel.ForeColor = System.Drawing.Color.FromArgb(80,102,94);
            sectionLabel.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
            sectionLabel.Text = "Categories";
            sectionLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // section
            section.Name = "section";
            section.Location = new System.Drawing.Point(24, 149);
            section.Size = new System.Drawing.Size(173, 382);
            section.TabIndex = 7;
            section.BackColor = System.Drawing.Color.FromArgb(255,255,255);
            section.ForeColor = System.Drawing.Color.FromArgb(14,65,56);
            section.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular);
            section.Items.AddRange(new object[] { "Pizza", "Hot Sandwiches", "Fries Sandwiches", "Burgers", "Wraps & Crepes", "Rizo & Pasta", "Breakfast", "Egyptian Meals", "Combos", "Sides & Extras", "Sweets", "Hot Drinks", "Cold Drinks" });
            section.IntegralHeight = false;
            section.ItemHeight = 26;
            // searchLabel
            searchLabel.Name = "searchLabel";
            searchLabel.Location = new System.Drawing.Point(211, 121);
            searchLabel.Size = new System.Drawing.Size(315, 26);
            searchLabel.TabIndex = 8;
            searchLabel.BackColor = System.Drawing.Color.FromArgb(247,247,241);
            searchLabel.ForeColor = System.Drawing.Color.FromArgb(80,102,94);
            searchLabel.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
            searchLabel.Text = "Search all meals";
            searchLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // search
            search.Name = "search";
            search.Location = new System.Drawing.Point(211, 149);
            search.Size = new System.Drawing.Size(315, 32);
            search.TabIndex = 9;
            search.BackColor = System.Drawing.Color.FromArgb(255,255,255);
            search.ForeColor = System.Drawing.Color.FromArgb(14,65,56);
            search.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular);

            // mealsLabel
            mealsLabel.Name = "mealsLabel";
            mealsLabel.Location = new System.Drawing.Point(211, 190);
            mealsLabel.Size = new System.Drawing.Size(315, 26);
            mealsLabel.TabIndex = 10;
            mealsLabel.BackColor = System.Drawing.Color.FromArgb(247,247,241);
            mealsLabel.ForeColor = System.Drawing.Color.FromArgb(80,102,94);
            mealsLabel.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
            mealsLabel.Text = "Menu   /   EGP";
            mealsLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // meals
            meals.Name = "meals";
            meals.Location = new System.Drawing.Point(211, 218);
            meals.Size = new System.Drawing.Size(315, 313);
            meals.TabIndex = 11;
            meals.BackColor = System.Drawing.Color.FromArgb(255,255,255);
            meals.ForeColor = System.Drawing.Color.FromArgb(14,65,56);
            meals.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular);
            meals.IntegralHeight = false;
            meals.HorizontalScrollbar = true;
            // choose
            choose.Name = "choose";
            choose.Location = new System.Drawing.Point(24, 553);
            choose.Size = new System.Drawing.Size(268, 40);
            choose.TabIndex = 12;
            choose.BackColor = System.Drawing.Color.FromArgb(255,196,86);
            choose.ForeColor = System.Drawing.Color.FromArgb(14,65,56);
            choose.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            choose.Text = "Add to bag";
            choose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            choose.FlatAppearance.BorderSize = 0;
            choose.UseVisualStyleBackColor = false;
            // history
            history.Name = "history";
            history.Location = new System.Drawing.Point(306, 553);
            history.Size = new System.Drawing.Size(220, 40);
            history.TabIndex = 13;
            history.BackColor = System.Drawing.Color.FromArgb(20,108,87);
            history.ForeColor = System.Drawing.Color.FromArgb(255,255,255);
            history.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            history.Text = "My orders";
            history.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            history.FlatAppearance.BorderSize = 0;
            history.UseVisualStyleBackColor = false;
            // basketLabel
            basketLabel.Name = "basketLabel";
            basketLabel.Location = new System.Drawing.Point(550, 121);
            basketLabel.Size = new System.Drawing.Size(385, 26);
            basketLabel.TabIndex = 14;
            basketLabel.BackColor = System.Drawing.Color.FromArgb(247,247,241);
            basketLabel.ForeColor = System.Drawing.Color.FromArgb(80,102,94);
            basketLabel.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
            basketLabel.Text = "Your bag";
            basketLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // basket
            basket.Name = "basket";
            basket.Location = new System.Drawing.Point(550, 149);
            basket.Size = new System.Drawing.Size(385, 193);
            basket.TabIndex = 15;
            basket.BackColor = System.Drawing.Color.FromArgb(255,255,255);
            basket.ForeColor = System.Drawing.Color.FromArgb(14,65,56);
            basket.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular);
            basket.IntegralHeight = false;
            // remove
            remove.Name = "remove";
            remove.Location = new System.Drawing.Point(550, 350);
            remove.Size = new System.Drawing.Size(115, 40);
            remove.TabIndex = 16;
            remove.BackColor = System.Drawing.Color.FromArgb(20,108,87);
            remove.ForeColor = System.Drawing.Color.FromArgb(255,255,255);
            remove.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            remove.Text = "Remove";
            remove.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            remove.FlatAppearance.BorderSize = 0;
            remove.UseVisualStyleBackColor = false;
            // clear
            clear.Name = "clear";
            clear.Location = new System.Drawing.Point(675, 350);
            clear.Size = new System.Drawing.Size(105, 40);
            clear.TabIndex = 17;
            clear.BackColor = System.Drawing.Color.FromArgb(20,108,87);
            clear.ForeColor = System.Drawing.Color.FromArgb(255,255,255);
            clear.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            clear.Text = "Clear bag";
            clear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            clear.FlatAppearance.BorderSize = 0;
            clear.UseVisualStyleBackColor = false;
            // pickupLabel
            pickupLabel.Name = "pickupLabel";
            pickupLabel.Location = new System.Drawing.Point(550, 412);
            pickupLabel.Size = new System.Drawing.Size(385, 26);
            pickupLabel.TabIndex = 18;
            pickupLabel.BackColor = System.Drawing.Color.FromArgb(247,247,241);
            pickupLabel.ForeColor = System.Drawing.Color.FromArgb(80,102,94);
            pickupLabel.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
            pickupLabel.Text = "Pickup date and time";
            pickupLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // pickup
            pickup.Name = "pickup";
            pickup.Location = new System.Drawing.Point(550, 440);
            pickup.Size = new System.Drawing.Size(385, 32);
            pickup.TabIndex = 19;
            pickup.BackColor = System.Drawing.Color.FromArgb(255,255,255);
            pickup.ForeColor = System.Drawing.Color.FromArgb(14,65,56);
            pickup.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular);
            pickup.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            pickup.CustomFormat = "dd MMM yyyy   HH:mm";
            // total
            total.Name = "total";
            total.Location = new System.Drawing.Point(550, 482);
            total.Size = new System.Drawing.Size(385, 54);
            total.TabIndex = 20;
            total.BackColor = System.Drawing.Color.FromArgb(247,247,241);
            total.ForeColor = System.Drawing.Color.FromArgb(14,65,56);
            total.Font = new System.Drawing.Font("Segoe UI", 19F, System.Drawing.FontStyle.Bold);
            total.Text = "EGP 0";
            total.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // checkout
            checkout.Name = "checkout";
            checkout.Location = new System.Drawing.Point(550, 553);
            checkout.Size = new System.Drawing.Size(385, 40);
            checkout.TabIndex = 21;
            checkout.BackColor = System.Drawing.Color.FromArgb(255,196,86);
            checkout.ForeColor = System.Drawing.Color.FromArgb(14,65,56);
            checkout.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            checkout.Text = "Place order";
            checkout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            checkout.FlatAppearance.BorderSize = 0;
            checkout.UseVisualStyleBackColor = false;
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            AutoScroll = true;
            BackColor = System.Drawing.Color.FromArgb(247,247,241);
            ClientSize = new System.Drawing.Size(960, 630);
            Controls.Add(checkout);
            Controls.Add(total);
            Controls.Add(pickup);
            Controls.Add(pickupLabel);
            Controls.Add(clear);
            Controls.Add(remove);
            Controls.Add(basket);
            Controls.Add(basketLabel);
            Controls.Add(history);
            Controls.Add(choose);
            Controls.Add(meals);
            Controls.Add(mealsLabel);
            Controls.Add(search);
            Controls.Add(searchLabel);
            Controls.Add(section);
            Controls.Add(sectionLabel);
            Controls.Add(logout);
            Controls.Add(phone);
            Controls.Add(more);
            Controls.Add(refresh);
            Controls.Add(caption);
            Controls.Add(decrease);
            Controls.Add(increase);
            Controls.Add(heading);
            Name = "CustomerForm";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "Galab On-The-Go  |  Customer";
            ResumeLayout(false);
            PerformLayout();
        }
        #endregion
        private System.Windows.Forms.Button increase;
        private System.Windows.Forms.Button decrease;
            private System.Windows.Forms.Label heading;
            private System.Windows.Forms.Label caption;
            private System.Windows.Forms.Button refresh;
            private System.Windows.Forms.Button more;
            private System.Windows.Forms.Button phone;
            private System.Windows.Forms.Button logout;
            private System.Windows.Forms.Label sectionLabel;
            private System.Windows.Forms.ListBox section;
            private System.Windows.Forms.Label searchLabel;
            private System.Windows.Forms.TextBox search;
            private System.Windows.Forms.Label mealsLabel;
            private System.Windows.Forms.ListBox meals;
            private System.Windows.Forms.Button choose;
            private System.Windows.Forms.Button history;
            private System.Windows.Forms.Label basketLabel;
            private System.Windows.Forms.ListBox basket;
            private System.Windows.Forms.Button remove;
            private System.Windows.Forms.Button clear;
            private System.Windows.Forms.Label pickupLabel;
            private System.Windows.Forms.DateTimePicker pickup;
            private System.Windows.Forms.Label total;
            private System.Windows.Forms.Button checkout;
    }
}