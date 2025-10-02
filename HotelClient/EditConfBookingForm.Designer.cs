namespace HotelClient
{
    partial class EditConfBookingForm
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
            cmbGuests = new ComboBox();
            label6 = new Label();
            txtNotes = new TextBox();
            label5 = new Label();
            btnAdd = new Button();
            btnCancel = new Button();
            btnClient = new Button();
            dtpEnd = new DateTimePicker();
            txtClient = new TextBox();
            dtpStart = new DateTimePicker();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            lblStatus = new Label();
            SuspendLayout();
            // 
            // cmbGuests
            // 
            cmbGuests.Font = new Font("Segoe UI", 10F);
            cmbGuests.FormattingEnabled = true;
            cmbGuests.Location = new Point(168, 143);
            cmbGuests.Name = "cmbGuests";
            cmbGuests.Size = new Size(332, 25);
            cmbGuests.TabIndex = 38;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 11F);
            label6.Location = new Point(17, 179);
            label6.Name = "label6";
            label6.Size = new Size(99, 20);
            label6.TabIndex = 37;
            label6.Text = "Примечания";
            // 
            // txtNotes
            // 
            txtNotes.Font = new Font("Segoe UI", 11F);
            txtNotes.Location = new Point(168, 176);
            txtNotes.Name = "txtNotes";
            txtNotes.Size = new Size(332, 27);
            txtNotes.TabIndex = 36;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 11F);
            label5.Location = new Point(17, 148);
            label5.Name = "label5";
            label5.Size = new Size(139, 20);
            label5.TabIndex = 35;
            label5.Text = "Количество гостей";
            // 
            // btnAdd
            // 
            btnAdd.Font = new Font("Segoe UI", 11F);
            btnAdd.Location = new Point(394, 218);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(106, 34);
            btnAdd.TabIndex = 34;
            btnAdd.Text = "Добавить";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnCancel
            // 
            btnCancel.Font = new Font("Segoe UI", 11F);
            btnCancel.Location = new Point(282, 218);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(106, 34);
            btnCancel.TabIndex = 33;
            btnCancel.Text = "Отмена";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click_1;
            // 
            // btnClient
            // 
            btnClient.Font = new Font("Segoe UI", 11F);
            btnClient.Location = new Point(506, 44);
            btnClient.Name = "btnClient";
            btnClient.Size = new Size(108, 27);
            btnClient.TabIndex = 32;
            btnClient.Text = "Выбрать";
            btnClient.UseVisualStyleBackColor = true;
            btnClient.Click += btnClient_Click;
            // 
            // dtpEnd
            // 
            dtpEnd.Font = new Font("Segoe UI", 11F);
            dtpEnd.Location = new Point(168, 110);
            dtpEnd.Name = "dtpEnd";
            dtpEnd.Size = new Size(332, 27);
            dtpEnd.TabIndex = 31;
            // 
            // txtClient
            // 
            txtClient.Font = new Font("Segoe UI", 11F);
            txtClient.Location = new Point(168, 44);
            txtClient.Name = "txtClient";
            txtClient.Size = new Size(332, 27);
            txtClient.TabIndex = 30;
            // 
            // dtpStart
            // 
            dtpStart.Font = new Font("Segoe UI", 11F);
            dtpStart.Location = new Point(168, 77);
            dtpStart.Name = "dtpStart";
            dtpStart.Size = new Size(332, 27);
            dtpStart.TabIndex = 29;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 11F);
            label4.Location = new Point(17, 115);
            label4.Name = "label4";
            label4.Size = new Size(100, 20);
            label4.TabIndex = 28;
            label4.Text = "Время конца";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 11F);
            label3.Location = new Point(17, 82);
            label3.Name = "label3";
            label3.Size = new Size(107, 20);
            label3.TabIndex = 27;
            label3.Text = "Время начала";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 11F);
            label2.Location = new Point(17, 47);
            label2.Name = "label2";
            label2.Size = new Size(58, 20);
            label2.TabIndex = 26;
            label2.Text = "Клиент";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14F);
            label1.Location = new Point(11, 11);
            label1.Name = "label1";
            label1.Size = new Size(289, 25);
            label1.TabIndex = 25;
            label1.Text = "Бронирование конференц-зала";
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Font = new Font("Segoe UI", 11F);
            lblStatus.Location = new Point(363, 15);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(0, 20);
            lblStatus.TabIndex = 39;
            // 
            // EditConfBookingForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(625, 262);
            Controls.Add(lblStatus);
            Controls.Add(cmbGuests);
            Controls.Add(label6);
            Controls.Add(txtNotes);
            Controls.Add(label5);
            Controls.Add(btnAdd);
            Controls.Add(btnCancel);
            Controls.Add(btnClient);
            Controls.Add(dtpEnd);
            Controls.Add(txtClient);
            Controls.Add(dtpStart);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "EditConfBookingForm";
            Text = "Редактирование записи бронирования конференц-зала";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cmbGuests;
        private Label label6;
        private TextBox txtNotes;
        private Label label5;
        private Button btnAdd;
        private Button btnCancel;
        private Button btnClient;
        private DateTimePicker dtpEnd;
        private TextBox txtClient;
        private DateTimePicker dtpStart;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private Label lblStatus;
    }
}