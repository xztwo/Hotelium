namespace HotelClient
{
    partial class ResetPasswordForm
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
            txtPassword = new TextBox();
            label1 = new Label();
            btnSave = new Button();
            btnGenerate = new Button();
            lblUserId = new Label();
            SuspendLayout();
            // 
            // txtPassword
            // 
            txtPassword.Font = new Font("Segoe UI", 11F);
            txtPassword.Location = new Point(12, 71);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(240, 27);
            txtPassword.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 11F);
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(299, 20);
            label1.TabIndex = 1;
            label1.Text = "Введите новый пароль или сгенерируйте";
            // 
            // btnSave
            // 
            btnSave.Location = new Point(258, 126);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(109, 41);
            btnSave.TabIndex = 2;
            btnSave.Text = "Сохранить";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // btnGenerate
            // 
            btnGenerate.Location = new Point(258, 71);
            btnGenerate.Name = "btnGenerate";
            btnGenerate.Size = new Size(109, 27);
            btnGenerate.TabIndex = 3;
            btnGenerate.Text = "Сгенерировать";
            btnGenerate.UseVisualStyleBackColor = true;
            btnGenerate.Click += btnGenerate_Click;
            // 
            // lblUserId
            // 
            lblUserId.AutoSize = true;
            lblUserId.Location = new Point(12, 53);
            lblUserId.Name = "lblUserId";
            lblUserId.Size = new Size(0, 15);
            lblUserId.TabIndex = 4;
            // 
            // ReserPasswordForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(379, 179);
            Controls.Add(lblUserId);
            Controls.Add(btnGenerate);
            Controls.Add(btnSave);
            Controls.Add(label1);
            Controls.Add(txtPassword);
            Name = "ReserPasswordForm";
            Text = "Сброс пароля сотрудника";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtPassword;
        private Label label1;
        private Button btnSave;
        private Button btnGenerate;
        private Label lblUserId;
    }
}