#nullable disable
namespace DBapplication
{
    partial class StockForm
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
            stockLabel = new System.Windows.Forms.Label();
            stock = new System.Windows.Forms.ListBox();
            supplierLabel = new System.Windows.Forms.Label();
            supplier = new System.Windows.Forms.ComboBox();
            qtyLabel = new System.Windows.Forms.Label();
            qty = new System.Windows.Forms.TextBox();
            costLabel = new System.Windows.Forms.Label();
            cost = new System.Windows.Forms.TextBox();
            noteLabel = new System.Windows.Forms.Label();
            note = new System.Windows.Forms.TextBox();
            receive = new System.Windows.Forms.Button();
            adjust = new System.Windows.Forms.Button();
            report = new System.Windows.Forms.Button();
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
            heading.Text = "    Ingredient stock";
            heading.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // caption
            caption.Name = "caption";
            caption.Location = new System.Drawing.Point(0, 66);
            caption.Size = new System.Drawing.Size(960, 36);
            caption.TabIndex = 1;
            caption.BackColor = System.Drawing.Color.FromArgb(221,236,228);
            caption.ForeColor = System.Drawing.Color.FromArgb(14,65,56);
            caption.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
            caption.Text = "    INVENTORY    /    Record deliveries, adjustments and shortages.";
            caption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // stockLabel
            stockLabel.Name = "stockLabel";
            stockLabel.Location = new System.Drawing.Point(24, 132);
            stockLabel.Size = new System.Drawing.Size(435, 26);
            stockLabel.TabIndex = 2;
            stockLabel.BackColor = System.Drawing.Color.FromArgb(247,247,241);
            stockLabel.ForeColor = System.Drawing.Color.FromArgb(80,102,94);
            stockLabel.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
            stockLabel.Text = "Ingredient and quantity on hand";
            stockLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // stock
            stock.Name = "stock";
            stock.Location = new System.Drawing.Point(24, 160);
            stock.Size = new System.Drawing.Size(435, 375);
            stock.TabIndex = 3;
            stock.BackColor = System.Drawing.Color.FromArgb(255,255,255);
            stock.ForeColor = System.Drawing.Color.FromArgb(14,65,56);
            stock.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular);
            stock.IntegralHeight = false;
            // supplierLabel
            supplierLabel.Name = "supplierLabel";
            supplierLabel.Location = new System.Drawing.Point(488, 132);
            supplierLabel.Size = new System.Drawing.Size(437, 26);
            supplierLabel.TabIndex = 4;
            supplierLabel.BackColor = System.Drawing.Color.FromArgb(247,247,241);
            supplierLabel.ForeColor = System.Drawing.Color.FromArgb(80,102,94);
            supplierLabel.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
            supplierLabel.Text = "Supplier";
            supplierLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // supplier
            supplier.Name = "supplier";
            supplier.Location = new System.Drawing.Point(488, 160);
            supplier.Size = new System.Drawing.Size(437, 32);
            supplier.TabIndex = 5;
            supplier.BackColor = System.Drawing.Color.FromArgb(255,255,255);
            supplier.ForeColor = System.Drawing.Color.FromArgb(14,65,56);
            supplier.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular);
            supplier.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            // qtyLabel
            qtyLabel.Name = "qtyLabel";
            qtyLabel.Location = new System.Drawing.Point(488, 214);
            qtyLabel.Size = new System.Drawing.Size(207, 26);
            qtyLabel.TabIndex = 6;
            qtyLabel.BackColor = System.Drawing.Color.FromArgb(247,247,241);
            qtyLabel.ForeColor = System.Drawing.Color.FromArgb(80,102,94);
            qtyLabel.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
            qtyLabel.Text = "Quantity";
            qtyLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // qty
            qty.Name = "qty";
            qty.Location = new System.Drawing.Point(488, 242);
            qty.Size = new System.Drawing.Size(207, 32);
            qty.TabIndex = 7;
            qty.BackColor = System.Drawing.Color.FromArgb(255,255,255);
            qty.ForeColor = System.Drawing.Color.FromArgb(14,65,56);
            qty.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular);

            // costLabel
            costLabel.Name = "costLabel";
            costLabel.Location = new System.Drawing.Point(711, 214);
            costLabel.Size = new System.Drawing.Size(214, 26);
            costLabel.TabIndex = 8;
            costLabel.BackColor = System.Drawing.Color.FromArgb(247,247,241);
            costLabel.ForeColor = System.Drawing.Color.FromArgb(80,102,94);
            costLabel.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
            costLabel.Text = "Unit cost in EGP";
            costLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // cost
            cost.Name = "cost";
            cost.Location = new System.Drawing.Point(711, 242);
            cost.Size = new System.Drawing.Size(214, 32);
            cost.TabIndex = 9;
            cost.BackColor = System.Drawing.Color.FromArgb(255,255,255);
            cost.ForeColor = System.Drawing.Color.FromArgb(14,65,56);
            cost.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular);

            // noteLabel
            noteLabel.Name = "noteLabel";
            noteLabel.Location = new System.Drawing.Point(488, 300);
            noteLabel.Size = new System.Drawing.Size(437, 26);
            noteLabel.TabIndex = 10;
            noteLabel.BackColor = System.Drawing.Color.FromArgb(247,247,241);
            noteLabel.ForeColor = System.Drawing.Color.FromArgb(80,102,94);
            noteLabel.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
            noteLabel.Text = "Reason or shortage details";
            noteLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // note
            note.Name = "note";
            note.Location = new System.Drawing.Point(488, 328);
            note.Size = new System.Drawing.Size(437, 73);
            note.TabIndex = 11;
            note.BackColor = System.Drawing.Color.FromArgb(255,255,255);
            note.ForeColor = System.Drawing.Color.FromArgb(14,65,56);
            note.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular);
            note.Multiline = true;
            // receive
            receive.Name = "receive";
            receive.Location = new System.Drawing.Point(488, 429);
            receive.Size = new System.Drawing.Size(437, 40);
            receive.TabIndex = 12;
            receive.BackColor = System.Drawing.Color.FromArgb(255,196,86);
            receive.ForeColor = System.Drawing.Color.FromArgb(14,65,56);
            receive.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            receive.Text = "Receive supplies";
            receive.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            receive.FlatAppearance.BorderSize = 0;
            receive.UseVisualStyleBackColor = false;
            // adjust
            adjust.Name = "adjust";
            adjust.Location = new System.Drawing.Point(488, 483);
            adjust.Size = new System.Drawing.Size(210, 40);
            adjust.TabIndex = 13;
            adjust.BackColor = System.Drawing.Color.FromArgb(20,108,87);
            adjust.ForeColor = System.Drawing.Color.FromArgb(255,255,255);
            adjust.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            adjust.Text = "Adjust stock";
            adjust.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            adjust.FlatAppearance.BorderSize = 0;
            adjust.UseVisualStyleBackColor = false;
            // report
            report.Name = "report";
            report.Location = new System.Drawing.Point(711, 483);
            report.Size = new System.Drawing.Size(214, 40);
            report.TabIndex = 14;
            report.BackColor = System.Drawing.Color.FromArgb(20,108,87);
            report.ForeColor = System.Drawing.Color.FromArgb(255,255,255);
            report.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            report.Text = "Report shortage";
            report.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            report.FlatAppearance.BorderSize = 0;
            report.UseVisualStyleBackColor = false;
            // close
            close.Name = "close";
            close.Location = new System.Drawing.Point(711, 550);
            close.Size = new System.Drawing.Size(214, 40);
            close.TabIndex = 15;
            close.BackColor = System.Drawing.Color.FromArgb(20,108,87);
            close.ForeColor = System.Drawing.Color.FromArgb(255,255,255);
            close.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            close.Text = "Back";
            close.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            close.FlatAppearance.BorderSize = 0;
            close.UseVisualStyleBackColor = false;
            suppliersButton = new System.Windows.Forms.Button();
            suppliersButton.Name = "suppliersButton";
            suppliersButton.Text = "Suppliers";
            suppliersButton.Location = new System.Drawing.Point(28, 628);
            suppliersButton.Size = new System.Drawing.Size(168, 40);
            suppliersButton.BackColor = System.Drawing.Color.FromArgb(20,108,87);
            suppliersButton.ForeColor = System.Drawing.Color.White;
            suppliersButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            suppliersButton.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            suppliersButton.UseVisualStyleBackColor = false;
            ingredientsButton = new System.Windows.Forms.Button();
            ingredientsButton.Name = "ingredientsButton";
            ingredientsButton.Text = "Ingredients";
            ingredientsButton.Location = new System.Drawing.Point(210, 628);
            ingredientsButton.Size = new System.Drawing.Size(168, 40);
            ingredientsButton.BackColor = System.Drawing.Color.FromArgb(20,108,87);
            ingredientsButton.ForeColor = System.Drawing.Color.White;
            ingredientsButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            ingredientsButton.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            ingredientsButton.UseVisualStyleBackColor = false;
            recipesButton = new System.Windows.Forms.Button();
            recipesButton.Name = "recipesButton";
            recipesButton.Text = "Meal recipes";
            recipesButton.Location = new System.Drawing.Point(392, 628);
            recipesButton.Size = new System.Drawing.Size(168, 40);
            recipesButton.BackColor = System.Drawing.Color.FromArgb(20,108,87);
            recipesButton.ForeColor = System.Drawing.Color.White;
            recipesButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            recipesButton.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            recipesButton.UseVisualStyleBackColor = false;
            purchasesButton = new System.Windows.Forms.Button();
            purchasesButton.Name = "purchasesButton";
            purchasesButton.Text = "Purchases";
            purchasesButton.Location = new System.Drawing.Point(574, 628);
            purchasesButton.Size = new System.Drawing.Size(168, 40);
            purchasesButton.BackColor = System.Drawing.Color.FromArgb(20,108,87);
            purchasesButton.ForeColor = System.Drawing.Color.White;
            purchasesButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            purchasesButton.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            purchasesButton.UseVisualStyleBackColor = false;
            activityButton = new System.Windows.Forms.Button();
            activityButton.Name = "activityButton";
            activityButton.Text = "Stock movements";
            activityButton.Location = new System.Drawing.Point(756, 628);
            activityButton.Size = new System.Drawing.Size(168, 40);
            activityButton.BackColor = System.Drawing.Color.FromArgb(20,108,87);
            activityButton.ForeColor = System.Drawing.Color.White;
            activityButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            activityButton.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            activityButton.UseVisualStyleBackColor = false;
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            AutoScroll = true;
            BackColor = System.Drawing.Color.FromArgb(247,247,241);
            ClientSize = new System.Drawing.Size(960, 690);
            Controls.Add(activityButton);
            Controls.Add(purchasesButton);
            Controls.Add(recipesButton);
            Controls.Add(ingredientsButton);
            Controls.Add(suppliersButton);
            Controls.Add(close);
            Controls.Add(report);
            Controls.Add(adjust);
            Controls.Add(receive);
            Controls.Add(note);
            Controls.Add(noteLabel);
            Controls.Add(cost);
            Controls.Add(costLabel);
            Controls.Add(qty);
            Controls.Add(qtyLabel);
            Controls.Add(supplier);
            Controls.Add(supplierLabel);
            Controls.Add(stock);
            Controls.Add(stockLabel);
            Controls.Add(caption);
            Controls.Add(heading);
            Name = "StockForm";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "Galab On-The-Go  |  Stock";
            ResumeLayout(false);
            PerformLayout();
        }
        #endregion
        private System.Windows.Forms.Button activityButton;
        private System.Windows.Forms.Button purchasesButton;
        private System.Windows.Forms.Button recipesButton;
        private System.Windows.Forms.Button ingredientsButton;
        private System.Windows.Forms.Button suppliersButton;
            private System.Windows.Forms.Label heading;
            private System.Windows.Forms.Label caption;
            private System.Windows.Forms.Label stockLabel;
            private System.Windows.Forms.ListBox stock;
            private System.Windows.Forms.Label supplierLabel;
            private System.Windows.Forms.ComboBox supplier;
            private System.Windows.Forms.Label qtyLabel;
            private System.Windows.Forms.TextBox qty;
            private System.Windows.Forms.Label costLabel;
            private System.Windows.Forms.TextBox cost;
            private System.Windows.Forms.Label noteLabel;
            private System.Windows.Forms.TextBox note;
            private System.Windows.Forms.Button receive;
            private System.Windows.Forms.Button adjust;
            private System.Windows.Forms.Button report;
            private System.Windows.Forms.Button close;
    }
}