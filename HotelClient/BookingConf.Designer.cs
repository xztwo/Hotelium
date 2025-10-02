namespace HotelClient
{
    partial class BookingConf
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            dtpCheckIn = new DateTimePicker();
            txtClient = new TextBox();
            dtpCheckOut = new DateTimePicker();
            btnClient = new Button();
            btnCancel = new Button();
            btnAdd = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14F);
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(289, 25);
            label1.TabIndex = 0;
            label1.Text = "Бронирование конференц-зала";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 11F);
            label2.Location = new Point(18, 45);
            label2.Name = "label2";
            label2.Size = new Size(58, 20);
            label2.TabIndex = 1;
            label2.Text = "Клиент";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 11F);
            label3.Location = new Point(18, 80);
            label3.Name = "label3";
            label3.Size = new Size(107, 20);
            label3.TabIndex = 2;
            label3.Text = "Время начала";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 11F);
            label4.Location = new Point(18, 113);
            label4.Name = "label4";
            label4.Size = new Size(100, 20);
            label4.TabIndex = 3;
            label4.Text = "Время конца";
            // 
            // dtpCheckIn
            // 
            dtpCheckIn.Font = new Font("Segoe UI", 11F);
            dtpCheckIn.Location = new Point(138, 75);
            dtpCheckIn.Name = "dtpCheckIn";
            dtpCheckIn.Size = new Size(332, 27);
            dtpCheckIn.TabIndex = 4;
            // 
            // txtClient
            // 
            txtClient.Font = new Font("Segoe UI", 11F);
            txtClient.Location = new Point(138, 42);
            txtClient.Name = "txtClient";
            txtClient.Size = new Size(332, 27);
            txtClient.TabIndex = 5;
            // 
            // dtpCheckOut
            // 
            dtpCheckOut.Font = new Font("Segoe UI", 11F);
            dtpCheckOut.Location = new Point(138, 108);
            dtpCheckOut.Name = "dtpCheckOut";
            dtpCheckOut.Size = new Size(332, 27);
            dtpCheckOut.TabIndex = 6;
            // 
            // btnClient
            // 
            btnClient.Font = new Font("Segoe UI", 11F);
            btnClient.Location = new Point(476, 41);
            btnClient.Name = "btnClient";
            btnClient.Size = new Size(108, 28);
            btnClient.TabIndex = 7;
            btnClient.Text = "Выбрать";
            btnClient.UseVisualStyleBackColor = true;
            // 
            // btnCancel
            // 
            btnCancel.Font = new Font("Segoe UI", 11F);
            btnCancel.Location = new Point(248, 161);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(108, 27);
            btnCancel.TabIndex = 8;
            btnCancel.Text = "Отмена";
            btnCancel.UseVisualStyleBackColor = true;
            // 
            // btnAdd
            // 
            btnAdd.Font = new Font("Segoe UI", 11F);
            btnAdd.Location = new Point(362, 161);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(108, 27);
            btnAdd.TabIndex = 9;
            btnAdd.Text = "Добавить";
            btnAdd.UseVisualStyleBackColor = true;
            // 
            // BookingConf
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(601, 210);
            Controls.Add(btnAdd);
            Controls.Add(btnCancel);
            Controls.Add(btnClient);
            Controls.Add(dtpCheckOut);
            Controls.Add(txtClient);
            Controls.Add(dtpCheckIn);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "BookingConf";
            Text = "Бронирование конференц-зала";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private DateTimePicker dtpCheckIn;
        private TextBox txtClient;
        private DateTimePicker dtpCheckOut;
        private Button btnClient;
        private Button btnCancel;
        private Button btnAdd;
    }
}