namespace HotelClient
{
    partial class EditBookingForm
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
            numGuest = new NumericUpDown();
            btnCancel = new Button();
            btnSave = new Button();
            lblGuests = new Label();
            lblCheckOut = new Label();
            lblCheckIn = new Label();
            lblRoomType = new Label();
            btnSelectClient = new Button();
            lblCustomer = new Label();
            cmbRoomType = new ComboBox();
            txtCustomerName = new TextBox();
            label1 = new Label();
            listBoxAvailableRooms = new ListBox();
            button1 = new Button();
            button2 = new Button();
            customCalendarIn = new CustomCalendar();
            customCalendarOut = new CustomCalendar();
            txtDateOut = new TextBox();
            txtDateIn = new TextBox();
            ((System.ComponentModel.ISupportInitialize)numGuest).BeginInit();
            SuspendLayout();
            // 
            // numGuest
            // 
            numGuest.Font = new Font("Segoe UI", 11F);
            numGuest.Location = new Point(167, 174);
            numGuest.Maximum = new decimal(new int[] { 10, 0, 0, 0 });
            numGuest.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numGuest.Name = "numGuest";
            numGuest.Size = new Size(328, 27);
            numGuest.TabIndex = 26;
            numGuest.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // btnCancel
            // 
            btnCancel.Font = new Font("Segoe UI", 11F);
            btnCancel.Location = new Point(672, 236);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(111, 33);
            btnCancel.TabIndex = 25;
            btnCancel.Text = "Отмена";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click_1;
            // 
            // btnSave
            // 
            btnSave.Font = new Font("Segoe UI", 11F);
            btnSave.Location = new Point(809, 236);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(111, 33);
            btnSave.TabIndex = 24;
            btnSave.Text = "Добавить";
            btnSave.UseVisualStyleBackColor = true;
            // 
            // lblGuests
            // 
            lblGuests.AutoSize = true;
            lblGuests.Font = new Font("Segoe UI", 11F);
            lblGuests.Location = new Point(18, 176);
            lblGuests.Name = "lblGuests";
            lblGuests.Size = new Size(139, 20);
            lblGuests.TabIndex = 23;
            lblGuests.Text = "Количество гостей";
            lblGuests.Click += lblGuests_Click;
            // 
            // lblCheckOut
            // 
            lblCheckOut.AutoSize = true;
            lblCheckOut.Font = new Font("Segoe UI", 11F);
            lblCheckOut.Location = new Point(18, 143);
            lblCheckOut.Name = "lblCheckOut";
            lblCheckOut.Size = new Size(95, 20);
            lblCheckOut.TabIndex = 21;
            lblCheckOut.Text = "Дата выезда";
            // 
            // lblCheckIn
            // 
            lblCheckIn.AutoSize = true;
            lblCheckIn.Font = new Font("Segoe UI", 11F);
            lblCheckIn.Location = new Point(18, 109);
            lblCheckIn.Name = "lblCheckIn";
            lblCheckIn.Size = new Size(91, 20);
            lblCheckIn.TabIndex = 19;
            lblCheckIn.Text = "Дата заезда";
            // 
            // lblRoomType
            // 
            lblRoomType.AutoSize = true;
            lblRoomType.Font = new Font("Segoe UI", 11F);
            lblRoomType.Location = new Point(18, 75);
            lblRoomType.Name = "lblRoomType";
            lblRoomType.Size = new Size(93, 20);
            lblRoomType.TabIndex = 18;
            lblRoomType.Text = "Тип номера";
            // 
            // btnSelectClient
            // 
            btnSelectClient.Font = new Font("Segoe UI", 11F);
            btnSelectClient.Location = new Point(501, 38);
            btnSelectClient.Name = "btnSelectClient";
            btnSelectClient.Size = new Size(111, 28);
            btnSelectClient.TabIndex = 17;
            btnSelectClient.Text = "Выбрать";
            btnSelectClient.UseVisualStyleBackColor = true;
            // 
            // lblCustomer
            // 
            lblCustomer.AutoSize = true;
            lblCustomer.Font = new Font("Segoe UI", 11F);
            lblCustomer.Location = new Point(18, 42);
            lblCustomer.Name = "lblCustomer";
            lblCustomer.Size = new Size(58, 20);
            lblCustomer.TabIndex = 16;
            lblCustomer.Text = "Клиент";
            // 
            // cmbRoomType
            // 
            cmbRoomType.Font = new Font("Segoe UI", 11F);
            cmbRoomType.FormattingEnabled = true;
            cmbRoomType.Location = new Point(167, 72);
            cmbRoomType.Name = "cmbRoomType";
            cmbRoomType.Size = new Size(328, 28);
            cmbRoomType.TabIndex = 15;
            // 
            // txtCustomerName
            // 
            txtCustomerName.Font = new Font("Segoe UI", 11F);
            txtCustomerName.Location = new Point(167, 38);
            txtCustomerName.Multiline = true;
            txtCustomerName.Name = "txtCustomerName";
            txtCustomerName.Size = new Size(328, 28);
            txtCustomerName.TabIndex = 14;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14F);
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(244, 25);
            label1.TabIndex = 27;
            label1.Text = "Изменение бронирования";
            // 
            // listBoxAvailableRooms
            // 
            listBoxAvailableRooms.Font = new Font("Segoe UI", 11F);
            listBoxAvailableRooms.FormattingEnabled = true;
            listBoxAvailableRooms.ItemHeight = 20;
            listBoxAvailableRooms.Location = new Point(18, 207);
            listBoxAvailableRooms.Name = "listBoxAvailableRooms";
            listBoxAvailableRooms.Size = new Size(477, 64);
            listBoxAvailableRooms.TabIndex = 28;
            // 
            // button1
            // 
            button1.Font = new Font("Segoe UI", 11F);
            button1.Location = new Point(501, 105);
            button1.Name = "button1";
            button1.Size = new Size(111, 28);
            button1.TabIndex = 29;
            button1.Text = "Выбрать";
            button1.UseVisualStyleBackColor = true;
            // 
            // button2
            // 
            button2.Font = new Font("Segoe UI", 11F);
            button2.Location = new Point(501, 139);
            button2.Name = "button2";
            button2.Size = new Size(111, 28);
            button2.TabIndex = 30;
            button2.Text = "Выбрать";
            button2.UseVisualStyleBackColor = true;
            // 
            // customCalendarIn
            // 
            customCalendarIn.Location = new Point(672, 38);
            customCalendarIn.Name = "customCalendarIn";
            customCalendarIn.Size = new Size(248, 192);
            customCalendarIn.TabIndex = 31;
            customCalendarIn.Visible = false;
            // 
            // customCalendarOut
            // 
            customCalendarOut.Location = new Point(672, 38);
            customCalendarOut.Name = "customCalendarOut";
            customCalendarOut.Size = new Size(248, 192);
            customCalendarOut.TabIndex = 32;
            customCalendarOut.Visible = false;
            // 
            // txtDateOut
            // 
            txtDateOut.Font = new Font("Segoe UI", 11F);
            txtDateOut.Location = new Point(167, 140);
            txtDateOut.Multiline = true;
            txtDateOut.Name = "txtDateOut";
            txtDateOut.Size = new Size(328, 28);
            txtDateOut.TabIndex = 34;
            // 
            // txtDateIn
            // 
            txtDateIn.Font = new Font("Segoe UI", 11F);
            txtDateIn.Location = new Point(167, 106);
            txtDateIn.Multiline = true;
            txtDateIn.Name = "txtDateIn";
            txtDateIn.Size = new Size(328, 28);
            txtDateIn.TabIndex = 33;
            // 
            // EditBookingForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(932, 281);
            Controls.Add(txtDateOut);
            Controls.Add(txtDateIn);
            Controls.Add(customCalendarIn);
            Controls.Add(customCalendarOut);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(listBoxAvailableRooms);
            Controls.Add(label1);
            Controls.Add(numGuest);
            Controls.Add(btnCancel);
            Controls.Add(btnSave);
            Controls.Add(lblGuests);
            Controls.Add(lblCheckOut);
            Controls.Add(lblCheckIn);
            Controls.Add(lblRoomType);
            Controls.Add(btnSelectClient);
            Controls.Add(lblCustomer);
            Controls.Add(cmbRoomType);
            Controls.Add(txtCustomerName);
            Name = "EditBookingForm";
            Text = "Изменение бронирования";
            ((System.ComponentModel.ISupportInitialize)numGuest).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private NumericUpDown numGuest;
        private Button btnCancel;
        private Button btnSave;
        private Label lblGuests;
        private Label lblCheckOut;
        private Label lblCheckIn;
        private Label lblRoomType;
        private Button btnSelectClient;
        private Label lblCustomer;
        private ComboBox cmbRoomType;
        private TextBox txtCustomerName;
        private Label label1;
        private ListBox listBoxAvailableRooms;
        private Button button1;
        private Button button2;
        private CustomCalendar customCalendarIn;
        private CustomCalendar customCalendarOut;
        private TextBox txtDateOut;
        private TextBox txtDateIn;
    }
}