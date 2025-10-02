namespace HotelClient
{
    partial class AddClient
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblLastName = new Label();
            txtLastName = new TextBox();
            lblFirstName = new Label();
            txtFirstName = new TextBox();
            lblMiddleName = new Label();
            txtMiddleName = new TextBox();
            lblPhone = new Label();
            lblPassportSeries = new Label();
            txtPassportSeries = new TextBox();
            lblPassportNumber = new Label();
            txtPassportNumber = new TextBox();
            lblEmail = new Label();
            txtEmail = new TextBox();
            btnAdd = new Button();
            btnCancel = new Button();
            label2 = new Label();
            lblPassport = new Label();
            mtbPhone = new MaskedTextBox();
            SuspendLayout();
            // 
            // lblLastName
            // 
            lblLastName.Font = new Font("Segoe UI", 11F);
            lblLastName.Location = new Point(30, 152);
            lblLastName.Name = "lblLastName";
            lblLastName.Size = new Size(88, 22);
            lblLastName.TabIndex = 15;
            lblLastName.Text = "Отчество";
            // 
            // txtLastName
            // 
            txtLastName.Font = new Font("Segoe UI", 11F);
            txtLastName.Location = new Point(30, 177);
            txtLastName.Name = "txtLastName";
            txtLastName.Size = new Size(333, 27);
            txtLastName.TabIndex = 14;
            // 
            // lblFirstName
            // 
            lblFirstName.Font = new Font("Segoe UI", 11F);
            lblFirstName.Location = new Point(30, 42);
            lblFirstName.Name = "lblFirstName";
            lblFirstName.Size = new Size(88, 22);
            lblFirstName.TabIndex = 13;
            lblFirstName.Text = "Фамилия";
            // 
            // txtFirstName
            // 
            txtFirstName.Font = new Font("Segoe UI", 11F);
            txtFirstName.Location = new Point(30, 67);
            txtFirstName.Name = "txtFirstName";
            txtFirstName.Size = new Size(333, 27);
            txtFirstName.TabIndex = 12;
            // 
            // lblMiddleName
            // 
            lblMiddleName.Font = new Font("Segoe UI", 11F);
            lblMiddleName.Location = new Point(30, 97);
            lblMiddleName.Name = "lblMiddleName";
            lblMiddleName.Size = new Size(88, 22);
            lblMiddleName.TabIndex = 11;
            lblMiddleName.Text = "Имя";
            // 
            // txtMiddleName
            // 
            txtMiddleName.Font = new Font("Segoe UI", 11F);
            txtMiddleName.Location = new Point(30, 122);
            txtMiddleName.Name = "txtMiddleName";
            txtMiddleName.Size = new Size(333, 27);
            txtMiddleName.TabIndex = 10;
            // 
            // lblPhone
            // 
            lblPhone.Font = new Font("Segoe UI", 11F);
            lblPhone.Location = new Point(30, 333);
            lblPhone.Name = "lblPhone";
            lblPhone.Size = new Size(88, 22);
            lblPhone.TabIndex = 9;
            lblPhone.Text = "Телефон";
            // 
            // lblPassportSeries
            // 
            lblPassportSeries.Font = new Font("Segoe UI", 10F);
            lblPassportSeries.Location = new Point(30, 227);
            lblPassportSeries.Name = "lblPassportSeries";
            lblPassportSeries.Size = new Size(88, 22);
            lblPassportSeries.TabIndex = 7;
            lblPassportSeries.Text = "Серия";
            // 
            // txtPassportSeries
            // 
            txtPassportSeries.Font = new Font("Segoe UI", 11F);
            txtPassportSeries.Location = new Point(30, 248);
            txtPassportSeries.MaxLength = 4;
            txtPassportSeries.Name = "txtPassportSeries";
            txtPassportSeries.Size = new Size(164, 27);
            txtPassportSeries.TabIndex = 6;
            // 
            // lblPassportNumber
            // 
            lblPassportNumber.Font = new Font("Segoe UI", 10F);
            lblPassportNumber.Location = new Point(199, 227);
            lblPassportNumber.Name = "lblPassportNumber";
            lblPassportNumber.Size = new Size(88, 22);
            lblPassportNumber.TabIndex = 5;
            lblPassportNumber.Text = "Номер";
            // 
            // txtPassportNumber
            // 
            txtPassportNumber.Font = new Font("Segoe UI", 11F);
            txtPassportNumber.Location = new Point(199, 248);
            txtPassportNumber.MaxLength = 6;
            txtPassportNumber.Name = "txtPassportNumber";
            txtPassportNumber.Size = new Size(164, 27);
            txtPassportNumber.TabIndex = 4;
            // 
            // lblEmail
            // 
            lblEmail.Font = new Font("Segoe UI", 11F);
            lblEmail.Location = new Point(30, 278);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(131, 22);
            lblEmail.TabIndex = 3;
            lblEmail.Text = "Email";
            lblEmail.Click += lblEmail_Click;
            // 
            // txtEmail
            // 
            txtEmail.Font = new Font("Segoe UI", 11F);
            txtEmail.Location = new Point(30, 303);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(333, 27);
            txtEmail.TabIndex = 2;
            // 
            // btnAdd
            // 
            btnAdd.Font = new Font("Segoe UI", 11F);
            btnAdd.Location = new Point(255, 391);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(108, 28);
            btnAdd.TabIndex = 1;
            btnAdd.Text = "Добавить";
            // 
            // btnCancel
            // 
            btnCancel.Font = new Font("Segoe UI", 11F);
            btnCancel.Location = new Point(30, 391);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(108, 28);
            btnCancel.TabIndex = 0;
            btnCancel.Text = "Назад";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 14F);
            label2.Location = new Point(12, 9);
            label2.Name = "label2";
            label2.Size = new Size(193, 25);
            label2.TabIndex = 17;
            label2.Text = "Добавление клиента";
            // 
            // lblPassport
            // 
            lblPassport.AutoSize = true;
            lblPassport.Font = new Font("Segoe UI", 11F);
            lblPassport.Location = new Point(30, 207);
            lblPassport.Name = "lblPassport";
            lblPassport.Size = new Size(68, 20);
            lblPassport.TabIndex = 18;
            lblPassport.Text = "Паспорт";
            // 
            // mtbPhone
            // 
            mtbPhone.Font = new Font("Segoe UI", 11F);
            mtbPhone.Location = new Point(30, 358);
            mtbPhone.Mask = "+7 (000) 000-00-00";
            mtbPhone.Name = "mtbPhone";
            mtbPhone.Size = new Size(333, 27);
            mtbPhone.TabIndex = 19;
            // 
            // AddClient
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(379, 433);
            Controls.Add(mtbPhone);
            Controls.Add(lblPassport);
            Controls.Add(label2);
            Controls.Add(btnCancel);
            Controls.Add(btnAdd);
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
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "AddClient";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Добавление нового клиента";
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblLastName;
        private TextBox txtLastName;
        private Label lblFirstName;
        private TextBox txtFirstName;
        private Label lblMiddleName;
        private TextBox txtMiddleName;
        private Label lblPhone;
        private Label lblPassportSeries;
        private TextBox txtPassportSeries;
        private Label lblPassportNumber;
        private TextBox txtPassportNumber;
        private Label lblEmail;
        private TextBox txtEmail;
        private Button btnAdd;
        private Button btnCancel;
        private Label label2;
        private Label lblPassport;
        // private MaskedTextBox maskedTextBox1; // Удаляем неиспользуемое поле
        private MaskedTextBox mtbPhone;
    }
}