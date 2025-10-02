namespace HotelClient
{
    partial class AddConfBookingForm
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
            label5 = new Label();
            txtNotes = new TextBox();
            label6 = new Label();
            cmbGuests = new ComboBox();
            SuspendLayout();
            // 
            // btnAdd
            // 
            btnAdd.Font = new Font("Segoe UI", 11F);
            btnAdd.Location = new Point(395, 216);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(106, 34);
            btnAdd.TabIndex = 19;
            btnAdd.Text = "Добавить";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnCancel
            // 
            btnCancel.Font = new Font("Segoe UI", 11F);
            btnCancel.Location = new Point(283, 216);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(106, 34);
            btnCancel.TabIndex = 18;
            btnCancel.Text = "Отмена";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // btnClient
            // 
            btnClient.Font = new Font("Segoe UI", 11F);
            btnClient.Location = new Point(507, 42);
            btnClient.Name = "btnClient";
            btnClient.Size = new Size(108, 27);
            btnClient.TabIndex = 17;
            btnClient.Text = "Выбрать";
            btnClient.UseVisualStyleBackColor = true;
            btnClient.Click += btnClient_Click;
            // 
            // dtpEnd
            // 
            dtpEnd.Font = new Font("Segoe UI", 11F);
            dtpEnd.Location = new Point(169, 108);
            dtpEnd.Name = "dtpEnd";
            dtpEnd.Size = new Size(332, 27);
            dtpEnd.TabIndex = 16;
            // 
            // txtClient
            // 
            txtClient.Font = new Font("Segoe UI", 11F);
            txtClient.Location = new Point(169, 42);
            txtClient.Name = "txtClient";
            txtClient.Size = new Size(332, 27);
            txtClient.TabIndex = 15;
            // 
            // dtpStart
            // 
            dtpStart.Font = new Font("Segoe UI", 11F);
            dtpStart.Location = new Point(169, 75);
            dtpStart.Name = "dtpStart";
            dtpStart.Size = new Size(332, 27);
            dtpStart.TabIndex = 14;
            dtpStart.ValueChanged += dtpCheckIn_ValueChanged;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 11F);
            label4.Location = new Point(18, 113);
            label4.Name = "label4";
            label4.Size = new Size(100, 20);
            label4.TabIndex = 13;
            label4.Text = "Время конца";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 11F);
            label3.Location = new Point(18, 80);
            label3.Name = "label3";
            label3.Size = new Size(107, 20);
            label3.TabIndex = 12;
            label3.Text = "Время начала";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 11F);
            label2.Location = new Point(18, 45);
            label2.Name = "label2";
            label2.Size = new Size(58, 20);
            label2.TabIndex = 11;
            label2.Text = "Клиент";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14F);
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(289, 25);
            label1.TabIndex = 10;
            label1.Text = "Бронирование конференц-зала";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 11F);
            label5.Location = new Point(18, 146);
            label5.Name = "label5";
            label5.Size = new Size(139, 20);
            label5.TabIndex = 21;
            label5.Text = "Количество гостей";
            // 
            // txtNotes
            // 
            txtNotes.Font = new Font("Segoe UI", 11F);
            txtNotes.Location = new Point(169, 174);
            txtNotes.Name = "txtNotes";
            txtNotes.Size = new Size(332, 27);
            txtNotes.TabIndex = 22;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 11F);
            label6.Location = new Point(18, 177);
            label6.Name = "label6";
            label6.Size = new Size(99, 20);
            label6.TabIndex = 23;
            label6.Text = "Примечания";
            // 
            // cmbGuests
            // 
            cmbGuests.Font = new Font("Segoe UI", 10F);
            cmbGuests.FormattingEnabled = true;
            cmbGuests.Location = new Point(169, 141);
            cmbGuests.Name = "cmbGuests";
            cmbGuests.Size = new Size(332, 25);
            cmbGuests.TabIndex = 24;
            // 
            // AddConfBookingForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(625, 262);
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
            Name = "AddConfBookingForm";
            Text = "Создание бронирования конференц-зала";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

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
        private Label label5;
        private TextBox txtNotes;
        private Label label6;
        private ComboBox cmbGuests;
    }
}