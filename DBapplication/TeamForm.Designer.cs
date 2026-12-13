#nullable disable
namespace DBapplication
{
    partial class TeamForm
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
            staffLabel = new System.Windows.Forms.Label();
            staff = new System.Windows.Forms.ListBox();
            fullNameLabel = new System.Windows.Forms.Label();
            fullName = new System.Windows.Forms.TextBox();
            emailLabel = new System.Windows.Forms.Label();
            email = new System.Windows.Forms.TextBox();
            passwordLabel = new System.Windows.Forms.Label();
            password = new System.Windows.Forms.TextBox();
            roleLabel = new System.Windows.Forms.Label();
            role = new System.Windows.Forms.ComboBox();
            create = new System.Windows.Forms.Button();
            toggle = new System.Windows.Forms.Button();
            close = new System.Windows.Forms.Button();
            usernameLabel = new System.Windows.Forms.Label();
            username = new System.Windows.Forms.TextBox();
            SuspendLayout();
            // usernameLabel
            usernameLabel.Name = "usernameLabel";
            usernameLabel.Location = new System.Drawing.Point(705, 374);
            usernameLabel.Size = new System.Drawing.Size(212, 26);
            usernameLabel.BackColor = System.Drawing.Color.FromArgb(247,247,241);
            usernameLabel.ForeColor = System.Drawing.Color.FromArgb(14,65,56);
            usernameLabel.Font = new System.Drawing.Font("Segoe UI", 10F);
            usernameLabel.Text = "Username (optional)";
            // username
            username.Name = "username";
            username.Location = new System.Drawing.Point(705, 402);
            username.Size = new System.Drawing.Size(212, 32);
            username.BackColor = System.Drawing.Color.FromArgb(255,255,255);
            username.ForeColor = System.Drawing.Color.FromArgb(14,65,56);
            username.Font = new System.Drawing.Font("Segoe UI", 10F);
            username.Text = "";
            // heading
            heading.Name = "heading";
            heading.Location = new System.Drawing.Point(0, 0);
            heading.Size = new System.Drawing.Size(960, 66);
            heading.TabIndex = 0;
            heading.BackColor = System.Drawing.Color.FromArgb(14,65,56);
            heading.ForeColor = System.Drawing.Color.FromArgb(255,255,255);
            heading.Font = new System.Drawing.Font("Segoe UI", 21F, System.Drawing.FontStyle.Bold);
            heading.Text = "    Staff accounts";
            heading.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // caption
            caption.Name = "caption";
            caption.Location = new System.Drawing.Point(0, 66);
            caption.Size = new System.Drawing.Size(960, 36);
            caption.TabIndex = 1;
            caption.BackColor = System.Drawing.Color.FromArgb(221,236,228);
            caption.ForeColor = System.Drawing.Color.FromArgb(14,65,56);
            caption.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
            caption.Text = "    MANAGER    /    Create a staff login or change access.";
            caption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // staffLabel
            staffLabel.Name = "staffLabel";
            staffLabel.Location = new System.Drawing.Point(25, 134);
            staffLabel.Size = new System.Drawing.Size(432, 26);
            staffLabel.TabIndex = 2;
            staffLabel.BackColor = System.Drawing.Color.FromArgb(247,247,241);
            staffLabel.ForeColor = System.Drawing.Color.FromArgb(80,102,94);
            staffLabel.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
            staffLabel.Text = "Employees";
            staffLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // staff
            staff.Name = "staff";
            staff.Location = new System.Drawing.Point(25, 162);
            staff.Size = new System.Drawing.Size(432, 363);
            staff.TabIndex = 3;
            staff.BackColor = System.Drawing.Color.FromArgb(255,255,255);
            staff.ForeColor = System.Drawing.Color.FromArgb(14,65,56);
            staff.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular);
            staff.IntegralHeight = false;
            // fullNameLabel
            fullNameLabel.Name = "fullNameLabel";
            fullNameLabel.Location = new System.Drawing.Point(485, 134);
            fullNameLabel.Size = new System.Drawing.Size(440, 26);
            fullNameLabel.TabIndex = 4;
            fullNameLabel.BackColor = System.Drawing.Color.FromArgb(247,247,241);
            fullNameLabel.ForeColor = System.Drawing.Color.FromArgb(80,102,94);
            fullNameLabel.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
            fullNameLabel.Text = "Full name";
            fullNameLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // fullName
            fullName.Name = "fullName";
            fullName.Location = new System.Drawing.Point(485, 162);
            fullName.Size = new System.Drawing.Size(440, 32);
            fullName.TabIndex = 5;
            fullName.BackColor = System.Drawing.Color.FromArgb(255,255,255);
            fullName.ForeColor = System.Drawing.Color.FromArgb(14,65,56);
            fullName.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular);

            // emailLabel
            emailLabel.Name = "emailLabel";
            emailLabel.Location = new System.Drawing.Point(485, 214);
            emailLabel.Size = new System.Drawing.Size(440, 26);
            emailLabel.TabIndex = 6;
            emailLabel.BackColor = System.Drawing.Color.FromArgb(247,247,241);
            emailLabel.ForeColor = System.Drawing.Color.FromArgb(80,102,94);
            emailLabel.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
            emailLabel.Text = "Email";
            emailLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // email
            email.Name = "email";
            email.Location = new System.Drawing.Point(485, 242);
            email.Size = new System.Drawing.Size(440, 32);
            email.TabIndex = 7;
            email.BackColor = System.Drawing.Color.FromArgb(255,255,255);
            email.ForeColor = System.Drawing.Color.FromArgb(14,65,56);
            email.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular);

            // passwordLabel
            passwordLabel.Name = "passwordLabel";
            passwordLabel.Location = new System.Drawing.Point(485, 294);
            passwordLabel.Size = new System.Drawing.Size(440, 26);
            passwordLabel.TabIndex = 8;
            passwordLabel.BackColor = System.Drawing.Color.FromArgb(247,247,241);
            passwordLabel.ForeColor = System.Drawing.Color.FromArgb(80,102,94);
            passwordLabel.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
            passwordLabel.Text = "Temporary password";
            passwordLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // password
            password.Name = "password";
            password.Location = new System.Drawing.Point(485, 322);
            password.Size = new System.Drawing.Size(440, 32);
            password.TabIndex = 9;
            password.BackColor = System.Drawing.Color.FromArgb(255,255,255);
            password.ForeColor = System.Drawing.Color.FromArgb(14,65,56);
            password.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular);
            password.UseSystemPasswordChar = true;
            // roleLabel
            roleLabel.Name = "roleLabel";
            roleLabel.Location = new System.Drawing.Point(485, 374);
            roleLabel.Size = new System.Drawing.Size(195, 26);
            roleLabel.TabIndex = 10;
            roleLabel.BackColor = System.Drawing.Color.FromArgb(247,247,241);
            roleLabel.ForeColor = System.Drawing.Color.FromArgb(80,102,94);
            roleLabel.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
            roleLabel.Text = "Role";
            roleLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // role
            role.Name = "role";
            role.Location = new System.Drawing.Point(485, 402);
            role.Size = new System.Drawing.Size(195, 32);
            role.TabIndex = 11;
            role.BackColor = System.Drawing.Color.FromArgb(255,255,255);
            role.ForeColor = System.Drawing.Color.FromArgb(14,65,56);
            role.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular);
            role.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            // create
            create.Name = "create";
            create.Location = new System.Drawing.Point(485, 475);
            create.Size = new System.Drawing.Size(440, 40);
            create.TabIndex = 12;
            create.BackColor = System.Drawing.Color.FromArgb(255,196,86);
            create.ForeColor = System.Drawing.Color.FromArgb(14,65,56);
            create.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            create.Text = "Create employee";
            create.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            create.FlatAppearance.BorderSize = 0;
            create.UseVisualStyleBackColor = false;
            // toggle
            toggle.Name = "toggle";
            toggle.Location = new System.Drawing.Point(25, 550);
            toggle.Size = new System.Drawing.Size(240, 40);
            toggle.TabIndex = 13;
            toggle.BackColor = System.Drawing.Color.FromArgb(20,108,87);
            toggle.ForeColor = System.Drawing.Color.FromArgb(255,255,255);
            toggle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            toggle.Text = "Enable or disable";
            toggle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            toggle.FlatAppearance.BorderSize = 0;
            toggle.UseVisualStyleBackColor = false;
            // close
            close.Name = "close";
            close.Location = new System.Drawing.Point(707, 550);
            close.Size = new System.Drawing.Size(218, 40);
            close.TabIndex = 14;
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
            Controls.Add(toggle);
            Controls.Add(create);
            Controls.Add(role);
            Controls.Add(roleLabel);
            Controls.Add(password);
            Controls.Add(passwordLabel);
            Controls.Add(email);
            Controls.Add(emailLabel);
            Controls.Add(fullName);
            Controls.Add(fullNameLabel);
            Controls.Add(staff);
            Controls.Add(staffLabel);
            Controls.Add(caption);
            Controls.Add(usernameLabel);
            Controls.Add(username);
            Controls.Add(heading);
            Name = "TeamForm";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "Galab On-The-Go  |  Team";
            ResumeLayout(false);
            PerformLayout();
        }
        #endregion
        private System.Windows.Forms.TextBox username;
        private System.Windows.Forms.Label usernameLabel;
            private System.Windows.Forms.Label heading;
            private System.Windows.Forms.Label caption;
            private System.Windows.Forms.Label staffLabel;
            private System.Windows.Forms.ListBox staff;
            private System.Windows.Forms.Label fullNameLabel;
            private System.Windows.Forms.TextBox fullName;
            private System.Windows.Forms.Label emailLabel;
            private System.Windows.Forms.TextBox email;
            private System.Windows.Forms.Label passwordLabel;
            private System.Windows.Forms.TextBox password;
            private System.Windows.Forms.Label roleLabel;
            private System.Windows.Forms.ComboBox role;
            private System.Windows.Forms.Button create;
            private System.Windows.Forms.Button toggle;
            private System.Windows.Forms.Button close;
    }
}