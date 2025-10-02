namespace HotelClient
{
    partial class BookingConfForm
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
            dgvConf = new DataGridView();
            groupBox1 = new GroupBox();
            btnDelete = new Button();
            btnEdit = new Button();
            btnAdd = new Button();
            groupBox2 = new GroupBox();
            txtFilter = new TextBox();
            groupBox3 = new GroupBox();
            btnEnd = new Button();
            btnCancel = new Button();
            btnBack = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvConf).BeginInit();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            SuspendLayout();
            // 
            // dgvConf
            // 
            dgvConf.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvConf.Location = new Point(6, 22);
            dgvConf.Name = "dgvConf";
            dgvConf.Size = new Size(800, 379);
            dgvConf.TabIndex = 0;
            dgvConf.SelectionChanged += dgvConf_SelectionChanged;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btnDelete);
            groupBox1.Controls.Add(btnEdit);
            groupBox1.Controls.Add(btnAdd);
            groupBox1.Location = new Point(12, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(200, 284);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            groupBox1.Text = "Действия";
            // 
            // btnDelete
            // 
            btnDelete.Font = new Font("Segoe UI", 11F);
            btnDelete.Location = new Point(20, 180);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(161, 42);
            btnDelete.TabIndex = 2;
            btnDelete.Text = "Удалить";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnEdit
            // 
            btnEdit.Font = new Font("Segoe UI", 11F);
            btnEdit.Location = new Point(20, 110);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(161, 42);
            btnEdit.TabIndex = 1;
            btnEdit.Text = "Редактировать";
            btnEdit.UseVisualStyleBackColor = true;
            btnEdit.Click += btnEdit_Click;
            // 
            // btnAdd
            // 
            btnAdd.Font = new Font("Segoe UI", 11F);
            btnAdd.Location = new Point(20, 41);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(161, 42);
            btnAdd.TabIndex = 0;
            btnAdd.Text = "Создать";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(txtFilter);
            groupBox2.Location = new Point(12, 302);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(200, 117);
            groupBox2.TabIndex = 2;
            groupBox2.TabStop = false;
            groupBox2.Text = "Поиск";
            // 
            // txtFilter
            // 
            txtFilter.Location = new Point(6, 22);
            txtFilter.Multiline = true;
            txtFilter.Name = "txtFilter";
            txtFilter.Size = new Size(188, 89);
            txtFilter.TabIndex = 0;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(dgvConf);
            groupBox3.Location = new Point(218, 12);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(812, 407);
            groupBox3.TabIndex = 3;
            groupBox3.TabStop = false;
            groupBox3.Text = "Бронирования конференц-зала";
            // 
            // btnEnd
            // 
            btnEnd.Font = new Font("Segoe UI", 11F);
            btnEnd.Location = new Point(881, 439);
            btnEnd.Name = "btnEnd";
            btnEnd.Size = new Size(149, 48);
            btnEnd.TabIndex = 4;
            btnEnd.Text = "Завершить";
            btnEnd.UseVisualStyleBackColor = true;
            btnEnd.Click += btnEnd_Click;
            // 
            // btnCancel
            // 
            btnCancel.Font = new Font("Segoe UI", 11F);
            btnCancel.Location = new Point(726, 439);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(149, 48);
            btnCancel.TabIndex = 5;
            btnCancel.Text = "Отменить";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // btnBack
            // 
            btnBack.Font = new Font("Segoe UI", 11F);
            btnBack.Location = new Point(12, 439);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(200, 48);
            btnBack.TabIndex = 6;
            btnBack.Text = "Назад";
            btnBack.UseVisualStyleBackColor = true;
            btnBack.Click += btnBack_Click;
            // 
            // BookingConfForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1042, 499);
            Controls.Add(btnBack);
            Controls.Add(btnCancel);
            Controls.Add(btnEnd);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Name = "BookingConfForm";
            Text = "Бронирование конференц-зала";
            ((System.ComponentModel.ISupportInitialize)dgvConf).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox3.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvConf;
        private GroupBox groupBox1;
        private Button btnDelete;
        private Button btnEdit;
        private Button btnAdd;
        private GroupBox groupBox2;
        private TextBox txtFilter;
        private GroupBox groupBox3;
        private Button btnEnd;
        private Button btnCancel;
        private Button btnBack;
    }
}