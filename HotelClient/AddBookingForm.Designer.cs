namespace HotelClient
{
    partial class AddBookingForm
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
            txtCustomerName = new TextBox();
            cmbRoomType = new ComboBox();
            lblCustomer = new Label();
            btnSelectClient = new Button();
            lblRoomType = new Label();
            lblCheckIn = new Label();
            lblCheckOut = new Label();
            lblGuests = new Label();
            btnSave = new Button();
            btnCancel = new Button();
            numGuest = new NumericUpDown();
            label1 = new Label();
            btnDateOut = new Button();
            btnDateIn = new Button();
            txtDateIn = new TextBox();
            txtDateOut = new TextBox();
            customCalendarIn = new CustomCalendar();
            customCalendarOut = new CustomCalendar();
            listBoxAvailableRooms = new ListBox();
            ((System.ComponentModel.ISupportInitialize)numGuest).BeginInit();
            SuspendLayout();
            // 
            // txtCustomerName
            // 
            txtCustomerName.BackColor = SystemColors.Window;
            txtCustomerName.Font = new Font("Segoe UI", 11F);
            txtCustomerName.Location = new Point(167, 38);
            txtCustomerName.Multiline = true;
            txtCustomerName.Name = "txtCustomerName";
            txtCustomerName.ReadOnly = true;
            txtCustomerName.Size = new Size(328, 28);
            txtCustomerName.TabIndex = 0;
            // 
            // cmbRoomType
            // 
            cmbRoomType.Font = new Font("Segoe UI", 11F);
            cmbRoomType.FormattingEnabled = true;
            cmbRoomType.Location = new Point(167, 72);
            cmbRoomType.Name = "cmbRoomType";
            cmbRoomType.Size = new Size(328, 28);
            cmbRoomType.TabIndex = 1;
            // 
            // lblCustomer
            // 
            lblCustomer.AutoSize = true;
            lblCustomer.Font = new Font("Segoe UI", 11F);
            lblCustomer.Location = new Point(18, 42);
            lblCustomer.Name = "lblCustomer";
            lblCustomer.Size = new Size(58, 20);
            lblCustomer.TabIndex = 2;
            lblCustomer.Text = "Клиент";
            // 
            // btnSelectClient
            // 
            btnSelectClient.Font = new Font("Segoe UI", 11F);
            btnSelectClient.Location = new Point(501, 38);
            btnSelectClient.Name = "btnSelectClient";
            btnSelectClient.Size = new Size(111, 28);
            btnSelectClient.TabIndex = 3;
            btnSelectClient.Text = "Выбрать";
            btnSelectClient.UseVisualStyleBackColor = true;
            btnSelectClient.Click += btnSelectClient_Click_1;
            // 
            // lblRoomType
            // 
            lblRoomType.AutoSize = true;
            lblRoomType.Font = new Font("Segoe UI", 11F);
            lblRoomType.Location = new Point(18, 75);
            lblRoomType.Name = "lblRoomType";
            lblRoomType.Size = new Size(93, 20);
            lblRoomType.TabIndex = 4;
            lblRoomType.Text = "Тип номера";
            // 
            // lblCheckIn
            // 
            lblCheckIn.AutoSize = true;
            lblCheckIn.Font = new Font("Segoe UI", 11F);
            lblCheckIn.Location = new Point(18, 109);
            lblCheckIn.Name = "lblCheckIn";
            lblCheckIn.Size = new Size(91, 20);
            lblCheckIn.TabIndex = 5;
            lblCheckIn.Text = "Дата заезда";
            // 
            // lblCheckOut
            // 
            lblCheckOut.AutoSize = true;
            lblCheckOut.Font = new Font("Segoe UI", 11F);
            lblCheckOut.Location = new Point(18, 143);
            lblCheckOut.Name = "lblCheckOut";
            lblCheckOut.Size = new Size(95, 20);
            lblCheckOut.TabIndex = 7;
            lblCheckOut.Text = "Дата выезда";
            // 
            // lblGuests
            // 
            lblGuests.AutoSize = true;
            lblGuests.Font = new Font("Segoe UI", 11F);
            lblGuests.Location = new Point(18, 176);
            lblGuests.Name = "lblGuests";
            lblGuests.Size = new Size(139, 20);
            lblGuests.TabIndex = 9;
            lblGuests.Text = "Количество гостей";
            // 
            // btnSave
            // 
            btnSave.Font = new Font("Segoe UI", 11F);
            btnSave.Location = new Point(809, 236);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(111, 33);
            btnSave.TabIndex = 11;
            btnSave.Text = "Создать";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click_1;
            // 
            // btnCancel
            // 
            btnCancel.Font = new Font("Segoe UI", 11F);
            btnCancel.Location = new Point(672, 236);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(111, 33);
            btnCancel.TabIndex = 12;
            btnCancel.Text = "Отмена";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click_1;
            // 
            // numGuest
            // 
            numGuest.Font = new Font("Segoe UI", 11F);
            numGuest.Location = new Point(167, 174);
            numGuest.Maximum = new decimal(new int[] { 10, 0, 0, 0 });
            numGuest.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numGuest.Name = "numGuest";
            numGuest.Size = new Size(328, 27);
            numGuest.TabIndex = 13;
            numGuest.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14F);
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(212, 25);
            label1.TabIndex = 14;
            label1.Text = "Бронирование номера";
            // 
            // btnDateOut
            // 
            btnDateOut.Font = new Font("Segoe UI", 11F);
            btnDateOut.Location = new Point(501, 140);
            btnDateOut.Name = "btnDateOut";
            btnDateOut.Size = new Size(111, 28);
            btnDateOut.TabIndex = 16;
            btnDateOut.Text = "Выбрать";
            btnDateOut.UseVisualStyleBackColor = true;
            btnDateOut.Click += btnDateOut_Click;
            // 
            // btnDateIn
            // 
            btnDateIn.Font = new Font("Segoe UI", 11F);
            btnDateIn.Location = new Point(501, 106);
            btnDateIn.Name = "btnDateIn";
            btnDateIn.Size = new Size(111, 28);
            btnDateIn.TabIndex = 17;
            btnDateIn.Text = "Выбрать";
            btnDateIn.UseVisualStyleBackColor = true;
            btnDateIn.Click += btnDateIn_Click;
            // 
            // txtDateIn
            // 
            txtDateIn.Font = new Font("Segoe UI", 11F);
            txtDateIn.Location = new Point(167, 106);
            txtDateIn.Multiline = true;
            txtDateIn.Name = "txtDateIn";
            txtDateIn.Size = new Size(328, 28);
            txtDateIn.TabIndex = 18;
            // 
            // txtDateOut
            // 
            txtDateOut.Font = new Font("Segoe UI", 11F);
            txtDateOut.Location = new Point(167, 140);
            txtDateOut.Multiline = true;
            txtDateOut.Name = "txtDateOut";
            txtDateOut.Size = new Size(328, 28);
            txtDateOut.TabIndex = 19;
            // 
            // customCalendarIn
            // 
            customCalendarIn.Location = new Point(672, 38);
            customCalendarIn.Name = "customCalendarIn";
            customCalendarIn.Size = new Size(248, 192);
            customCalendarIn.TabIndex = 21;
            customCalendarIn.Visible = false;
            customCalendarIn.DateSelected += customCalendarIn_DateSelected_1;
            // 
            // customCalendarOut
            // 
            customCalendarOut.Location = new Point(672, 38);
            customCalendarOut.Name = "customCalendarOut";
            customCalendarOut.Size = new Size(248, 192);
            customCalendarOut.TabIndex = 22;
            customCalendarOut.Visible = false;
            customCalendarOut.DateSelected += customCalendarOut_DateSelected_1;
            // 
            // listBoxAvailableRooms
            // 
            listBoxAvailableRooms.Font = new Font("Segoe UI", 11F);
            listBoxAvailableRooms.FormattingEnabled = true;
            listBoxAvailableRooms.ItemHeight = 20;
            listBoxAvailableRooms.Location = new Point(18, 207);
            listBoxAvailableRooms.Name = "listBoxAvailableRooms";
            listBoxAvailableRooms.Size = new Size(477, 64);
            listBoxAvailableRooms.TabIndex = 23;
            listBoxAvailableRooms.MouseDoubleClick += listBoxAvailableRooms_MouseDoubleClick;
            // 
            // AddBookingForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(932, 281);
            Controls.Add(listBoxAvailableRooms);
            Controls.Add(customCalendarIn);
            Controls.Add(customCalendarOut);
            Controls.Add(txtDateOut);
            Controls.Add(txtDateIn);
            Controls.Add(btnDateIn);
            Controls.Add(btnDateOut);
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
            Name = "AddBookingForm";
            Text = "Создание бронирования";
            Load += AddBookingForm_Load;
            ((System.ComponentModel.ISupportInitialize)numGuest).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtCustomerName;
        private ComboBox cmbRoomType;
        private Label lblCustomer;
        private Button btnSelectClient;
        private Label lblRoomType;
        private Label lblCheckIn;
        private Label lblCheckOut;
        private Label lblGuests;
        private Button btnSave;
        private Button btnCancel;
        private NumericUpDown numGuest;
        private Label label1;
        private Button btnDateOut;
        private Button btnDateIn;
        private TextBox txtDateIn;
        private TextBox txtDateOut;
        private CustomCalendar customCalendarIn;
        private CustomCalendar customCalendarOut;
        private ListBox listBoxAvailableRooms;
    }
}