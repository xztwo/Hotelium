namespace HotelClient
{
    partial class AddAccomWithoutBookingForm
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
            listBoxAvailableRooms = new ListBox();
            customCalendarIn = new CustomCalendar();
            txtDateOut = new TextBox();
            txtDateIn = new TextBox();
            btnDateIn = new Button();
            btnDateOut = new Button();
            numGuest = new NumericUpDown();
            btnCancel = new Button();
            btnSave = new Button();
            lblGuests = new Label();
            lblCheckOut = new Label();
            lblCheckIn = new Label();
            lblRoomType = new Label();
            cmbRoomType = new ComboBox();
            label2 = new Label();
            btnAddGuest = new Button();
            customCalendarOut = new CustomCalendar();
            txtGuestsList = new ListBox();
            ((System.ComponentModel.ISupportInitialize)numGuest).BeginInit();
            SuspendLayout();
            // 
            // listBoxAvailableRooms
            // 
            listBoxAvailableRooms.Font = new Font("Segoe UI", 11F);
            listBoxAvailableRooms.FormattingEnabled = true;
            listBoxAvailableRooms.ItemHeight = 20;
            listBoxAvailableRooms.Location = new Point(12, 342);
            listBoxAvailableRooms.Name = "listBoxAvailableRooms";
            listBoxAvailableRooms.Size = new Size(477, 64);
            listBoxAvailableRooms.TabIndex = 37;
            // 
            // customCalendarIn
            // 
            customCalendarIn.Location = new Point(631, 110);
            customCalendarIn.Name = "customCalendarIn";
            customCalendarIn.Size = new Size(248, 192);
            customCalendarIn.TabIndex = 36;
            customCalendarIn.Visible = false;
            customCalendarIn.DateSelected += customCalendarIn_DateSelected;
            // 
            // txtDateOut
            // 
            txtDateOut.Font = new Font("Segoe UI", 11F);
            txtDateOut.Location = new Point(161, 121);
            txtDateOut.Multiline = true;
            txtDateOut.Name = "txtDateOut";
            txtDateOut.Size = new Size(328, 28);
            txtDateOut.TabIndex = 35;
            // 
            // txtDateIn
            // 
            txtDateIn.Font = new Font("Segoe UI", 11F);
            txtDateIn.Location = new Point(161, 87);
            txtDateIn.Multiline = true;
            txtDateIn.Name = "txtDateIn";
            txtDateIn.Size = new Size(328, 28);
            txtDateIn.TabIndex = 34;
            // 
            // btnDateIn
            // 
            btnDateIn.Font = new Font("Segoe UI", 11F);
            btnDateIn.Location = new Point(495, 87);
            btnDateIn.Name = "btnDateIn";
            btnDateIn.Size = new Size(111, 28);
            btnDateIn.TabIndex = 33;
            btnDateIn.Text = "Выбрать";
            btnDateIn.UseVisualStyleBackColor = true;
            btnDateIn.Click += btnDateIn_Click_1;
            // 
            // btnDateOut
            // 
            btnDateOut.Font = new Font("Segoe UI", 11F);
            btnDateOut.Location = new Point(495, 121);
            btnDateOut.Name = "btnDateOut";
            btnDateOut.Size = new Size(111, 28);
            btnDateOut.TabIndex = 32;
            btnDateOut.Text = "Выбрать";
            btnDateOut.UseVisualStyleBackColor = true;
            btnDateOut.Click += btnDateOut_Click_1;
            // 
            // numGuest
            // 
            numGuest.Font = new Font("Segoe UI", 11F);
            numGuest.Location = new Point(161, 155);
            numGuest.Maximum = new decimal(new int[] { 10, 0, 0, 0 });
            numGuest.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numGuest.Name = "numGuest";
            numGuest.Size = new Size(328, 27);
            numGuest.TabIndex = 31;
            numGuest.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // btnCancel
            // 
            btnCancel.Font = new Font("Segoe UI", 11F);
            btnCancel.Location = new Point(633, 373);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(111, 33);
            btnCancel.TabIndex = 30;
            btnCancel.Text = "Отмена";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click_1;
            // 
            // btnSave
            // 
            btnSave.Font = new Font("Segoe UI", 11F);
            btnSave.Location = new Point(768, 373);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(111, 33);
            btnSave.TabIndex = 29;
            btnSave.Text = "Создать";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click_1;
            // 
            // lblGuests
            // 
            lblGuests.AutoSize = true;
            lblGuests.Font = new Font("Segoe UI", 11F);
            lblGuests.Location = new Point(12, 157);
            lblGuests.Name = "lblGuests";
            lblGuests.Size = new Size(139, 20);
            lblGuests.TabIndex = 28;
            lblGuests.Text = "Количество гостей";
            // 
            // lblCheckOut
            // 
            lblCheckOut.AutoSize = true;
            lblCheckOut.Font = new Font("Segoe UI", 11F);
            lblCheckOut.Location = new Point(12, 124);
            lblCheckOut.Name = "lblCheckOut";
            lblCheckOut.Size = new Size(95, 20);
            lblCheckOut.TabIndex = 27;
            lblCheckOut.Text = "Дата выезда";
            // 
            // lblCheckIn
            // 
            lblCheckIn.AutoSize = true;
            lblCheckIn.Font = new Font("Segoe UI", 11F);
            lblCheckIn.Location = new Point(12, 90);
            lblCheckIn.Name = "lblCheckIn";
            lblCheckIn.Size = new Size(91, 20);
            lblCheckIn.TabIndex = 26;
            lblCheckIn.Text = "Дата заезда";
            // 
            // lblRoomType
            // 
            lblRoomType.AutoSize = true;
            lblRoomType.Font = new Font("Segoe UI", 11F);
            lblRoomType.Location = new Point(12, 56);
            lblRoomType.Name = "lblRoomType";
            lblRoomType.Size = new Size(93, 20);
            lblRoomType.TabIndex = 25;
            lblRoomType.Text = "Тип номера";
            // 
            // cmbRoomType
            // 
            cmbRoomType.Font = new Font("Segoe UI", 11F);
            cmbRoomType.FormattingEnabled = true;
            cmbRoomType.Location = new Point(161, 53);
            cmbRoomType.Name = "cmbRoomType";
            cmbRoomType.Size = new Size(328, 28);
            cmbRoomType.TabIndex = 24;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 11F);
            label2.Location = new Point(12, 192);
            label2.Name = "label2";
            label2.Size = new Size(171, 20);
            label2.TabIndex = 38;
            label2.Text = "Выберите постояльцев";
            // 
            // btnAddGuest
            // 
            btnAddGuest.Font = new Font("Microsoft Sans Serif", 11F);
            btnAddGuest.Location = new Point(189, 188);
            btnAddGuest.Name = "btnAddGuest";
            btnAddGuest.Size = new Size(300, 28);
            btnAddGuest.TabIndex = 39;
            btnAddGuest.Text = "Перейти";
            btnAddGuest.UseVisualStyleBackColor = true;
            btnAddGuest.Click += btnAddGuest_Click_1;
            // 
            // customCalendarOut
            // 
            customCalendarOut.Location = new Point(631, 110);
            customCalendarOut.Name = "customCalendarOut";
            customCalendarOut.Size = new Size(248, 192);
            customCalendarOut.TabIndex = 41;
            customCalendarOut.Visible = false;
            customCalendarOut.DateSelected += customCalendarOut_DateSelected;
            // 
            // txtGuestsList
            // 
            txtGuestsList.FormattingEnabled = true;
            txtGuestsList.ItemHeight = 15;
            txtGuestsList.Location = new Point(12, 226);
            txtGuestsList.Name = "txtGuestsList";
            txtGuestsList.Size = new Size(477, 94);
            txtGuestsList.TabIndex = 42;
            txtGuestsList.MouseDoubleClick += txtGuestsList_MouseDoubleClick;
            // 
            // AddAccomWithoutBookingForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(891, 415);
            Controls.Add(txtGuestsList);
            Controls.Add(customCalendarIn);
            Controls.Add(customCalendarOut);
            Controls.Add(label2);
            Controls.Add(btnAddGuest);
            Controls.Add(listBoxAvailableRooms);
            Controls.Add(txtDateOut);
            Controls.Add(txtDateIn);
            Controls.Add(btnDateIn);
            Controls.Add(btnDateOut);
            Controls.Add(numGuest);
            Controls.Add(btnCancel);
            Controls.Add(btnSave);
            Controls.Add(lblGuests);
            Controls.Add(lblCheckOut);
            Controls.Add(lblCheckIn);
            Controls.Add(lblRoomType);
            Controls.Add(cmbRoomType);
            Name = "AddAccomWithoutBookingForm";
            Text = "Создать проживание без бронирования";
            Load += AddAccomWithoutBookingForm_Load_1;
            ((System.ComponentModel.ISupportInitialize)numGuest).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private ListBox listBoxAvailableRooms;
        private CustomCalendar customCalendarIn;
        private TextBox txtDateOut;
        private TextBox txtDateIn;
        private Button btnDateIn;
        private Button btnDateOut;
        private NumericUpDown numGuest;
        private Button btnCancel;
        private Button btnSave;
        private Label lblGuests;
        private Label lblCheckOut;
        private Label lblCheckIn;
        private Label lblRoomType;
        private ComboBox cmbRoomType;
        private Label label2;
        private Button btnAddGuest;
        private CustomCalendar customCalendarOut;
        private ListBox txtGuestsList;
    }
}