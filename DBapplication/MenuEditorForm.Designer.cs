#nullable disable
namespace DBapplication
{
    partial class MenuEditorForm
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
            mealsLabel = new System.Windows.Forms.Label();
            meals = new System.Windows.Forms.ListBox();
            mealLabel = new System.Windows.Forms.Label();
            meal = new System.Windows.Forms.TextBox();
            categoryLabel = new System.Windows.Forms.Label();
            category = new System.Windows.Forms.ComboBox();
            descriptionLabel = new System.Windows.Forms.Label();
            description = new System.Windows.Forms.TextBox();
            priceLabel = new System.Windows.Forms.Label();
            price = new System.Windows.Forms.TextBox();
            save = new System.Windows.Forms.Button();
            reset = new System.Windows.Forms.Button();
            hide = new System.Windows.Forms.Button();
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
            heading.Text = "    Menu and prices";
            heading.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // caption
            caption.Name = "caption";
            caption.Location = new System.Drawing.Point(0, 66);
            caption.Size = new System.Drawing.Size(960, 36);
            caption.TabIndex = 1;
            caption.BackColor = System.Drawing.Color.FromArgb(221,236,228);
            caption.ForeColor = System.Drawing.Color.FromArgb(14,65,56);
            caption.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
            caption.Text = "    MANAGER    /    Select a meal to update its details or create a new one.";
            caption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // mealsLabel
            mealsLabel.Name = "mealsLabel";
            mealsLabel.Location = new System.Drawing.Point(28, 135);
            mealsLabel.Size = new System.Drawing.Size(422, 26);
            mealsLabel.TabIndex = 2;
            mealsLabel.BackColor = System.Drawing.Color.FromArgb(247,247,241);
            mealsLabel.ForeColor = System.Drawing.Color.FromArgb(80,102,94);
            mealsLabel.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
            mealsLabel.Text = "Menu";
            mealsLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // meals
            meals.Name = "meals";
            meals.Location = new System.Drawing.Point(28, 163);
            meals.Size = new System.Drawing.Size(422, 370);
            meals.TabIndex = 3;
            meals.BackColor = System.Drawing.Color.FromArgb(255,255,255);
            meals.ForeColor = System.Drawing.Color.FromArgb(14,65,56);
            meals.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular);
            meals.IntegralHeight = false;
            // mealLabel
            mealLabel.Name = "mealLabel";
            mealLabel.Location = new System.Drawing.Point(480, 135);
            mealLabel.Size = new System.Drawing.Size(442, 26);
            mealLabel.TabIndex = 4;
            mealLabel.BackColor = System.Drawing.Color.FromArgb(247,247,241);
            mealLabel.ForeColor = System.Drawing.Color.FromArgb(80,102,94);
            mealLabel.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
            mealLabel.Text = "Name";
            mealLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // meal
            meal.Name = "meal";
            meal.Location = new System.Drawing.Point(480, 163);
            meal.Size = new System.Drawing.Size(442, 32);
            meal.TabIndex = 5;
            meal.BackColor = System.Drawing.Color.FromArgb(255,255,255);
            meal.ForeColor = System.Drawing.Color.FromArgb(14,65,56);
            meal.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular);

            // categoryLabel
            categoryLabel.Name = "categoryLabel";
            categoryLabel.Location = new System.Drawing.Point(480, 218);
            categoryLabel.Size = new System.Drawing.Size(442, 26);
            categoryLabel.TabIndex = 6;
            categoryLabel.BackColor = System.Drawing.Color.FromArgb(247,247,241);
            categoryLabel.ForeColor = System.Drawing.Color.FromArgb(80,102,94);
            categoryLabel.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
            categoryLabel.Text = "Category";
            categoryLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // category
            category.Name = "category";
            category.Location = new System.Drawing.Point(480, 246);
            category.Size = new System.Drawing.Size(442, 32);
            category.TabIndex = 7;
            category.BackColor = System.Drawing.Color.FromArgb(255,255,255);
            category.ForeColor = System.Drawing.Color.FromArgb(14,65,56);
            category.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular);
            category.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            // descriptionLabel
            descriptionLabel.Name = "descriptionLabel";
            descriptionLabel.Location = new System.Drawing.Point(480, 301);
            descriptionLabel.Size = new System.Drawing.Size(442, 26);
            descriptionLabel.TabIndex = 8;
            descriptionLabel.BackColor = System.Drawing.Color.FromArgb(247,247,241);
            descriptionLabel.ForeColor = System.Drawing.Color.FromArgb(80,102,94);
            descriptionLabel.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
            descriptionLabel.Text = "Description";
            descriptionLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // description
            description.Name = "description";
            description.Location = new System.Drawing.Point(480, 329);
            description.Size = new System.Drawing.Size(442, 32);
            description.TabIndex = 9;
            description.BackColor = System.Drawing.Color.FromArgb(255,255,255);
            description.ForeColor = System.Drawing.Color.FromArgb(14,65,56);
            description.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular);

            // priceLabel
            priceLabel.Name = "priceLabel";
            priceLabel.Location = new System.Drawing.Point(480, 384);
            priceLabel.Size = new System.Drawing.Size(442, 26);
            priceLabel.TabIndex = 10;
            priceLabel.BackColor = System.Drawing.Color.FromArgb(247,247,241);
            priceLabel.ForeColor = System.Drawing.Color.FromArgb(80,102,94);
            priceLabel.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
            priceLabel.Text = "Price in EGP";
            priceLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // price
            price.Name = "price";
            price.Location = new System.Drawing.Point(480, 412);
            price.Size = new System.Drawing.Size(442, 32);
            price.TabIndex = 11;
            price.BackColor = System.Drawing.Color.FromArgb(255,255,255);
            price.ForeColor = System.Drawing.Color.FromArgb(14,65,56);
            price.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular);

            // save
            save.Name = "save";
            save.Location = new System.Drawing.Point(480, 490);
            save.Size = new System.Drawing.Size(214, 40);
            save.TabIndex = 12;
            save.BackColor = System.Drawing.Color.FromArgb(255,196,86);
            save.ForeColor = System.Drawing.Color.FromArgb(14,65,56);
            save.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            save.Text = "Save meal";
            save.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            save.FlatAppearance.BorderSize = 0;
            save.UseVisualStyleBackColor = false;
            // reset
            reset.Name = "reset";
            reset.Location = new System.Drawing.Point(708, 490);
            reset.Size = new System.Drawing.Size(214, 40);
            reset.TabIndex = 13;
            reset.BackColor = System.Drawing.Color.FromArgb(20,108,87);
            reset.ForeColor = System.Drawing.Color.FromArgb(255,255,255);
            reset.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            reset.Text = "New meal";
            reset.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            reset.FlatAppearance.BorderSize = 0;
            reset.UseVisualStyleBackColor = false;
            // hide
            hide.Name = "hide";
            hide.Location = new System.Drawing.Point(28, 548);
            hide.Size = new System.Drawing.Size(215, 40);
            hide.TabIndex = 14;
            hide.BackColor = System.Drawing.Color.FromArgb(20,108,87);
            hide.ForeColor = System.Drawing.Color.FromArgb(255,255,255);
            hide.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            hide.Text = "Hide or restore";
            hide.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            hide.FlatAppearance.BorderSize = 0;
            hide.UseVisualStyleBackColor = false;
            // close
            close.Name = "close";
            close.Location = new System.Drawing.Point(708, 548);
            close.Size = new System.Drawing.Size(214, 40);
            close.TabIndex = 15;
            close.BackColor = System.Drawing.Color.FromArgb(20,108,87);
            close.ForeColor = System.Drawing.Color.FromArgb(255,255,255);
            close.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            close.Text = "Back";
            close.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            close.FlatAppearance.BorderSize = 0;
            close.UseVisualStyleBackColor = false;
            categoriesButton = new System.Windows.Forms.Button();
            categoriesButton.Name = "categoriesButton";
            categoriesButton.Text = "Food categories";
            categoriesButton.Location = new System.Drawing.Point(480, 550);
            categoriesButton.Size = new System.Drawing.Size(213, 40);
            categoriesButton.BackColor = System.Drawing.Color.FromArgb(20,108,87);
            categoriesButton.ForeColor = System.Drawing.Color.White;
            categoriesButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            categoriesButton.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            categoriesButton.UseVisualStyleBackColor = false;
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            AutoScroll = true;
            BackColor = System.Drawing.Color.FromArgb(247,247,241);
            ClientSize = new System.Drawing.Size(960, 630);
            Controls.Add(categoriesButton);
            Controls.Add(close);
            Controls.Add(hide);
            Controls.Add(reset);
            Controls.Add(save);
            Controls.Add(price);
            Controls.Add(priceLabel);
            Controls.Add(description);
            Controls.Add(descriptionLabel);
            Controls.Add(category);
            Controls.Add(categoryLabel);
            Controls.Add(meal);
            Controls.Add(mealLabel);
            Controls.Add(meals);
            Controls.Add(mealsLabel);
            Controls.Add(caption);
            Controls.Add(heading);
            Name = "MenuEditorForm";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "Galab On-The-Go  |  MenuEditor";
            ResumeLayout(false);
            PerformLayout();
        }
        #endregion
        private System.Windows.Forms.Button categoriesButton;
            private System.Windows.Forms.Label heading;
            private System.Windows.Forms.Label caption;
            private System.Windows.Forms.Label mealsLabel;
            private System.Windows.Forms.ListBox meals;
            private System.Windows.Forms.Label mealLabel;
            private System.Windows.Forms.TextBox meal;
            private System.Windows.Forms.Label categoryLabel;
            private System.Windows.Forms.ComboBox category;
            private System.Windows.Forms.Label descriptionLabel;
            private System.Windows.Forms.TextBox description;
            private System.Windows.Forms.Label priceLabel;
            private System.Windows.Forms.TextBox price;
            private System.Windows.Forms.Button save;
            private System.Windows.Forms.Button reset;
            private System.Windows.Forms.Button hide;
            private System.Windows.Forms.Button close;
    }
}