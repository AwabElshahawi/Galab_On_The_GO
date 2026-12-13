#nullable disable
namespace DBapplication
{
    partial class KitchenForm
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
            hint = new System.Windows.Forms.Label();
            prepare = new System.Windows.Forms.Button();
            ready = new System.Windows.Forms.Button();
            reject = new System.Windows.Forms.Button();
            shortage = new System.Windows.Forms.Button();
            history = new System.Windows.Forms.Button();
            popular = new System.Windows.Forms.Button();
            SuspendLayout();
            // history
            history.Name = "history";
            history.Location = new System.Drawing.Point(625, 502);
            history.Size = new System.Drawing.Size(145, 38);
            history.BackColor = System.Drawing.Color.FromArgb(20,108,87);
            history.ForeColor = System.Drawing.Color.FromArgb(255,255,255);
            history.Font = new System.Drawing.Font("Segoe UI", 10F);
            history.Text = "Completed";
            // popular
            popular.Name = "popular";
            popular.Location = new System.Drawing.Point(780, 502);
            popular.Size = new System.Drawing.Size(153, 38);
            popular.BackColor = System.Drawing.Color.FromArgb(20,108,87);
            popular.ForeColor = System.Drawing.Color.FromArgb(255,255,255);
            popular.Font = new System.Drawing.Font("Segoe UI", 10F);
            popular.Text = "Popular meals";
            // heading
            heading.Name = "heading";
            heading.Location = new System.Drawing.Point(0, 0);
            heading.Size = new System.Drawing.Size(960, 66);
            heading.TabIndex = 0;
            heading.BackColor = System.Drawing.Color.FromArgb(14,65,56);
            heading.ForeColor = System.Drawing.Color.FromArgb(255,255,255);
            heading.Font = new System.Drawing.Font("Segoe UI", 21F, System.Drawing.FontStyle.Bold);
            heading.Text = "    Kitchen queue";
            heading.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // caption
            caption.Name = "caption";
            caption.Location = new System.Drawing.Point(0, 66);
            caption.Size = new System.Drawing.Size(960, 36);
            caption.TabIndex = 1;
            caption.BackColor = System.Drawing.Color.FromArgb(221,236,228);
            caption.ForeColor = System.Drawing.Color.FromArgb(14,65,56);
            caption.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
            caption.Text = "    KITCHEN    /    Select a ticket to see quantities, sugar, extras and notes.";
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
            // hint
            hint.Name = "hint";
            hint.Location = new System.Drawing.Point(24, 496);
            hint.Size = new System.Drawing.Size(586, 30);
            hint.TabIndex = 10;
            hint.BackColor = System.Drawing.Color.FromArgb(247,247,241);
            hint.ForeColor = System.Drawing.Color.FromArgb(14,65,56);
            hint.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular);
            hint.Text = "Start preparing deducts recipe stock.";
            hint.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // prepare
            prepare.Name = "prepare";
            prepare.Location = new System.Drawing.Point(24, 564);
            prepare.Size = new System.Drawing.Size(218, 40);
            prepare.TabIndex = 11;
            prepare.BackColor = System.Drawing.Color.FromArgb(255,196,86);
            prepare.ForeColor = System.Drawing.Color.FromArgb(14,65,56);
            prepare.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            prepare.Text = "Start preparing";
            prepare.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            prepare.FlatAppearance.BorderSize = 0;
            prepare.UseVisualStyleBackColor = false;
            // ready
            ready.Name = "ready";
            ready.Location = new System.Drawing.Point(255, 564);
            ready.Size = new System.Drawing.Size(218, 40);
            ready.TabIndex = 12;
            ready.BackColor = System.Drawing.Color.FromArgb(20,108,87);
            ready.ForeColor = System.Drawing.Color.FromArgb(255,255,255);
            ready.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            ready.Text = "Mark ready";
            ready.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            ready.FlatAppearance.BorderSize = 0;
            ready.UseVisualStyleBackColor = false;
            // reject
            reject.Name = "reject";
            reject.Location = new System.Drawing.Point(486, 564);
            reject.Size = new System.Drawing.Size(218, 40);
            reject.TabIndex = 13;
            reject.BackColor = System.Drawing.Color.FromArgb(20,108,87);
            reject.ForeColor = System.Drawing.Color.FromArgb(255,255,255);
            reject.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            reject.Text = "Unavailable";
            reject.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            reject.FlatAppearance.BorderSize = 0;
            reject.UseVisualStyleBackColor = false;
            // shortage
            shortage.Name = "shortage";
            shortage.Location = new System.Drawing.Point(717, 564);
            shortage.Size = new System.Drawing.Size(218, 40);
            shortage.TabIndex = 14;
            shortage.BackColor = System.Drawing.Color.FromArgb(20,108,87);
            shortage.ForeColor = System.Drawing.Color.FromArgb(255,255,255);
            shortage.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            shortage.Text = "Report shortage";
            shortage.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            shortage.FlatAppearance.BorderSize = 0;
            shortage.UseVisualStyleBackColor = false;
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            AutoScroll = true;
            BackColor = System.Drawing.Color.FromArgb(247,247,241);
            ClientSize = new System.Drawing.Size(960, 630);
            Controls.Add(shortage);
            Controls.Add(reject);
            Controls.Add(ready);
            Controls.Add(prepare);
            Controls.Add(hint);
            Controls.Add(details);
            Controls.Add(detailsLabel);
            Controls.Add(tickets);
            Controls.Add(ticketsLabel);
            Controls.Add(logout);
            Controls.Add(phone);
            Controls.Add(more);
            Controls.Add(refresh);
            Controls.Add(caption);
            Controls.Add(history);
            Controls.Add(popular);
            Controls.Add(heading);
            Name = "KitchenForm";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "Galab On-The-Go  |  Kitchen";
            ResumeLayout(false);
            PerformLayout();
        }
        #endregion
        private System.Windows.Forms.Button popular;
        private System.Windows.Forms.Button history;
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
            private System.Windows.Forms.Label hint;
            private System.Windows.Forms.Button prepare;
            private System.Windows.Forms.Button ready;
            private System.Windows.Forms.Button reject;
            private System.Windows.Forms.Button shortage;
    }
}