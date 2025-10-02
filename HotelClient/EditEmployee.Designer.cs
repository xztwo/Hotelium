namespace HotelClient
{
    partial class EditEmployee
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btnGenerate = new Button();
            txtPassword = new TextBox();
            label12 = new Label();
            label11 = new Label();
            txtLogin = new TextBox();
            label10 = new Label();
            btnBack = new Button();
            btnSave = new Button();
            cmbRole = new ComboBox();
            label8 = new Label();
            label1 = new Label();
            lblUserId = new Label();
            SuspendLayout();
            // 
            // btnGenerate
            // 
            btnGenerate.Location = new Point(285, 255);
            btnGenerate.Name = "btnGenerate";
            btnGenerate.Size = new Size(101, 27);
            btnGenerate.TabIndex = 35;
            btnGenerate.Text = "Сгенерировать";
            btnGenerate.UseVisualStyleBackColor = true;
            btnGenerate.Click += btnGenerate_Click_1;
            // 
            // txtPassword
            // 
            txtPassword.Font = new Font("Segoe UI", 11F);
            txtPassword.Location = new Point(12, 255);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(267, 27);
            txtPassword.TabIndex = 34;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Segoe UI", 10F);
            label12.Location = new Point(12, 233);
            label12.Name = "label12";
            label12.Size = new Size(56, 19);
            label12.TabIndex = 33;
            label12.Text = "Пароль";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI", 10F);
            label11.Location = new Point(12, 86);
            label11.Name = "label11";
            label11.Size = new Size(47, 19);
            label11.TabIndex = 32;
            label11.Text = "Логин";
            // 
            // txtLogin
            // 
            txtLogin.Font = new Font("Segoe UI", 11F);
            txtLogin.Location = new Point(12, 108);
            txtLogin.Name = "txtLogin";
            txtLogin.Size = new Size(267, 27);
            txtLogin.TabIndex = 31;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 11F);
            label10.Location = new Point(12, 43);
            label10.Name = "label10";
            label10.Size = new Size(207, 20);
            label10.TabIndex = 30;
            label10.Text = "Данные для входа в систему";
            // 
            // btnBack
            // 
            btnBack.Font = new Font("Segoe UI", 11F);
            btnBack.Location = new Point(12, 308);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(108, 28);
            btnBack.TabIndex = 29;
            btnBack.Text = "Назад";
            btnBack.UseVisualStyleBackColor = true;
            btnBack.Click += btnBack_Click_1;
            // 
            // btnSave
            // 
            btnSave.Font = new Font("Segoe UI", 11F);
            btnSave.Location = new Point(171, 308);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(108, 28);
            btnSave.TabIndex = 28;
            btnSave.Text = "Сохранить";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click_1;
            // 
            // cmbRole
            // 
            cmbRole.Font = new Font("Segoe UI", 11F);
            cmbRole.FormattingEnabled = true;
            cmbRole.Location = new Point(12, 182);
            cmbRole.Name = "cmbRole";
            cmbRole.Size = new Size(267, 28);
            cmbRole.TabIndex = 27;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 11F);
            label8.Location = new Point(12, 159);
            label8.Name = "label8";
            label8.Size = new Size(42, 20);
            label8.TabIndex = 26;
            label8.Text = "Роль";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14F);
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(214, 25);
            label1.TabIndex = 25;
            label1.Text = "Изменение сотрудника";
            // 
            // lblUserId
            // 
            lblUserId.AutoSize = true;
            lblUserId.Location = new Point(232, 9);
            lblUserId.Name = "lblUserId";
            lblUserId.Size = new Size(0, 15);
            lblUserId.TabIndex = 36;
            // 
            // EditEmployee
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(389, 351);
            Controls.Add(lblUserId);
            Controls.Add(btnGenerate);
            Controls.Add(txtPassword);
            Controls.Add(label12);
            Controls.Add(label11);
            Controls.Add(txtLogin);
            Controls.Add(label10);
            Controls.Add(btnBack);
            Controls.Add(btnSave);
            Controls.Add(cmbRole);
            Controls.Add(label8);
            Controls.Add(label1);
            Name = "EditEmployee";
            Text = "Изменение данных сотрудников";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnGenerate;
        private TextBox txtPassword;
        private Label label12;
        private Label label11;
        private TextBox txtLogin;
        private Label label10;
        private Button btnBack;
        private Button btnSave;
        private ComboBox cmbRole;
        private Label label8;
        private Label label1;
        private Label lblUserId;
    }
}