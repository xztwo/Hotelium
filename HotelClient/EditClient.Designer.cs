namespace HotelClient
{
    partial class EditClient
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
            lblPassport = new Label();
            label2 = new Label();
            btnCancel = new Button();
            btnSave = new Button();
            txtEmail = new TextBox();
            lblEmail = new Label();
            txtPassportNumber = new TextBox();
            lblPassportNumber = new Label();
            txtPassportSeries = new TextBox();
            lblPassportSeries = new Label();
            lblPhone = new Label();
            txtMiddleName = new TextBox();
            lblMiddleName = new Label();
            txtFirstName = new TextBox();
            lblFirstName = new Label();
            txtLastName = new TextBox();
            lblLastName = new Label();
            mtbPhone = new MaskedTextBox();
            SuspendLayout();
            // 
            // lblPassport
            // 
            lblPassport.AutoSize = true;
            lblPassport.Font = new Font("Segoe UI", 11F);
            lblPassport.Location = new Point(30, 207);
            lblPassport.Name = "lblPassport";
            lblPassport.Size = new Size(68, 20);
            lblPassport.TabIndex = 36;
            lblPassport.Text = "Паспорт";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 14F);
            label2.Location = new Point(12, 9);
            label2.Name = "label2";
            label2.Size = new Size(253, 25);
            label2.TabIndex = 35;
            label2.Text = "Изменение данных клиента";
            // 
            // btnCancel
            // 
            btnCancel.Font = new Font("Segoe UI", 11F);
            btnCancel.Location = new Point(30, 391);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(108, 28);
            btnCancel.TabIndex = 19;
            btnCancel.Text = "Назад";
            // 
            // btnSave
            // 
            btnSave.Font = new Font("Segoe UI", 11F);
            btnSave.Location = new Point(255, 391);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(108, 28);
            btnSave.TabIndex = 20;
            btnSave.Text = "Сохранить";
            // 
            // txtEmail
            // 
            txtEmail.Font = new Font("Segoe UI", 11F);
            txtEmail.Location = new Point(30, 303);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(333, 27);
            txtEmail.TabIndex = 21;
            // 
            // lblEmail
            // 
            lblEmail.Font = new Font("Segoe UI", 11F);
            lblEmail.Location = new Point(30, 278);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(131, 22);
            lblEmail.TabIndex = 22;
            lblEmail.Text = "Email";
            // 
            // txtPassportNumber
            // 
            txtPassportNumber.Font = new Font("Segoe UI", 11F);
            txtPassportNumber.Location = new Point(199, 248);
            txtPassportNumber.Name = "txtPassportNumber";
            txtPassportNumber.Size = new Size(164, 27);
            txtPassportNumber.TabIndex = 23;
            // 
            // lblPassportNumber
            // 
            lblPassportNumber.Font = new Font("Segoe UI", 10F);
            lblPassportNumber.Location = new Point(199, 227);
            lblPassportNumber.Name = "lblPassportNumber";
            lblPassportNumber.Size = new Size(88, 18);
            lblPassportNumber.TabIndex = 24;
            lblPassportNumber.Text = "Номер";
            lblPassportNumber.Click += lblPassportNumber_Click;
            // 
            // txtPassportSeries
            // 
            txtPassportSeries.Font = new Font("Segoe UI", 11F);
            txtPassportSeries.Location = new Point(30, 248);
            txtPassportSeries.Name = "txtPassportSeries";
            txtPassportSeries.Size = new Size(164, 27);
            txtPassportSeries.TabIndex = 25;
            // 
            // lblPassportSeries
            // 
            lblPassportSeries.Font = new Font("Segoe UI", 10F);
            lblPassportSeries.Location = new Point(30, 227);
            lblPassportSeries.Name = "lblPassportSeries";
            lblPassportSeries.Size = new Size(88, 18);
            lblPassportSeries.TabIndex = 26;
            lblPassportSeries.Text = "Серия";
            // 
            // lblPhone
            // 
            lblPhone.Font = new Font("Segoe UI", 11F);
            lblPhone.Location = new Point(30, 333);
            lblPhone.Name = "lblPhone";
            lblPhone.Size = new Size(88, 22);
            lblPhone.TabIndex = 28;
            lblPhone.Text = "Телефон";
            // 
            // txtMiddleName
            // 
            txtMiddleName.Font = new Font("Segoe UI", 11F);
            txtMiddleName.Location = new Point(30, 122);
            txtMiddleName.Name = "txtMiddleName";
            txtMiddleName.Size = new Size(333, 27);
            txtMiddleName.TabIndex = 29;
            // 
            // lblMiddleName
            // 
            lblMiddleName.Font = new Font("Segoe UI", 11F);
            lblMiddleName.Location = new Point(30, 97);
            lblMiddleName.Name = "lblMiddleName";
            lblMiddleName.Size = new Size(88, 22);
            lblMiddleName.TabIndex = 30;
            lblMiddleName.Text = "Имя";
            // 
            // txtFirstName
            // 
            txtFirstName.Font = new Font("Segoe UI", 11F);
            txtFirstName.Location = new Point(30, 67);
            txtFirstName.Name = "txtFirstName";
            txtFirstName.Size = new Size(333, 27);
            txtFirstName.TabIndex = 31;
            // 
            // lblFirstName
            // 
            lblFirstName.Font = new Font("Segoe UI", 11F);
            lblFirstName.Location = new Point(30, 42);
            lblFirstName.Name = "lblFirstName";
            lblFirstName.Size = new Size(88, 22);
            lblFirstName.TabIndex = 32;
            lblFirstName.Text = "Фамилия";
            // 
            // txtLastName
            // 
            txtLastName.Font = new Font("Segoe UI", 11F);
            txtLastName.Location = new Point(30, 177);
            txtLastName.Name = "txtLastName";
            txtLastName.Size = new Size(333, 27);
            txtLastName.TabIndex = 33;
            // 
            // lblLastName
            // 
            lblLastName.Font = new Font("Segoe UI", 11F);
            lblLastName.Location = new Point(30, 152);
            lblLastName.Name = "lblLastName";
            lblLastName.Size = new Size(88, 22);
            lblLastName.TabIndex = 34;
            lblLastName.Text = "Отчество";
            // 
            // mtbPhone
            // 
            mtbPhone.Font = new Font("Segoe UI", 11F);
            mtbPhone.Location = new Point(30, 358);
            mtbPhone.Mask = "+7 (000) 000-00-00";
            mtbPhone.Name = "mtbPhone";
            mtbPhone.Size = new Size(333, 27);
            mtbPhone.TabIndex = 37;
            // 
            // EditClient
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(379, 433);
            Controls.Add(mtbPhone);
            Controls.Add(lblPassport);
            Controls.Add(label2);
            Controls.Add(btnCancel);
            Controls.Add(btnSave);
            Controls.Add(txtEmail);
            Controls.Add(lblEmail);
            Controls.Add(txtPassportNumber);
            Controls.Add(lblPassportNumber);
            Controls.Add(txtPassportSeries);
            Controls.Add(lblPassportSeries);
            Controls.Add(lblPhone);
            Controls.Add(txtMiddleName);
            Controls.Add(lblMiddleName);
            Controls.Add(txtFirstName);
            Controls.Add(lblFirstName);
            Controls.Add(txtLastName);
            Controls.Add(lblLastName);
            Name = "EditClient";
            Text = "Изменение данных клиента";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblPassport;
        private Label label2;
        private Button btnCancel;
        private Button btnSave;
        private TextBox txtEmail;
        private Label lblEmail;
        private TextBox txtPassportNumber;
        private Label lblPassportNumber;
        private TextBox txtPassportSeries;
        private Label lblPassportSeries;
        private Label lblPhone;
        private TextBox txtMiddleName;
        private Label lblMiddleName;
        private TextBox txtFirstName;
        private Label lblFirstName;
        private TextBox txtLastName;
        private Label lblLastName;
        private MaskedTextBox mtbPhone;
    }
}