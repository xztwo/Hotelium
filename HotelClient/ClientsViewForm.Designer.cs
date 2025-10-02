namespace HotelClient
{
    partial class ClientsViewForm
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
            dataGridViewClients = new DataGridView();
            groupBox1 = new GroupBox();
            btnDelete = new Button();
            btnEdit = new Button();
            btnAdd = new Button();
            groupBox2 = new GroupBox();
            label1 = new Label();
            txtSearch = new TextBox();
            groupBox3 = new GroupBox();
            button1 = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridViewClients).BeginInit();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            SuspendLayout();
            // 
            // dataGridViewClients
            // 
            dataGridViewClients.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridViewClients.Location = new Point(6, 28);
            dataGridViewClients.Name = "dataGridViewClients";
            dataGridViewClients.Size = new Size(1000, 403);
            dataGridViewClients.TabIndex = 0;
            dataGridViewClients.CellDoubleClick += dataGridViewClients_CellDoubleClick;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btnDelete);
            groupBox1.Controls.Add(btnEdit);
            groupBox1.Controls.Add(btnAdd);
            groupBox1.Font = new Font("Segoe UI", 12F);
            groupBox1.Location = new Point(12, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(244, 257);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            groupBox1.Text = "Действия";
            // 
            // btnDelete
            // 
            btnDelete.Font = new Font("Segoe UI", 11F);
            btnDelete.Location = new Point(55, 159);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(135, 42);
            btnDelete.TabIndex = 2;
            btnDelete.Text = "Удалить";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnEdit
            // 
            btnEdit.Font = new Font("Segoe UI", 11F);
            btnEdit.Location = new Point(55, 111);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(135, 42);
            btnEdit.TabIndex = 1;
            btnEdit.Text = "Редактировать";
            btnEdit.UseVisualStyleBackColor = true;
            btnEdit.Click += btnEdit_Click;
            // 
            // btnAdd
            // 
            btnAdd.Font = new Font("Segoe UI", 11F);
            btnAdd.Location = new Point(55, 63);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(135, 42);
            btnAdd.TabIndex = 0;
            btnAdd.Text = "Добавить";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(label1);
            groupBox2.Controls.Add(txtSearch);
            groupBox2.Font = new Font("Segoe UI", 12F);
            groupBox2.Location = new Point(12, 275);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(249, 131);
            groupBox2.TabIndex = 2;
            groupBox2.TabStop = false;
            groupBox2.Text = "Поиск";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 11F);
            label1.Location = new Point(8, 19);
            label1.Name = "label1";
            label1.Size = new Size(236, 20);
            label1.TabIndex = 2;
            label1.Text = "Введите информацию о клиенте";
            // 
            // txtSearch
            // 
            txtSearch.Font = new Font("Segoe UI", 11F);
            txtSearch.Location = new Point(6, 37);
            txtSearch.Multiline = true;
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(237, 88);
            txtSearch.TabIndex = 1;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(dataGridViewClients);
            groupBox3.Font = new Font("Segoe UI", 12F);
            groupBox3.Location = new Point(267, 12);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(1012, 437);
            groupBox3.TabIndex = 3;
            groupBox3.TabStop = false;
            groupBox3.Text = "Список клиентов";
            // 
            // button1
            // 
            button1.Font = new Font("Segoe UI", 11F);
            button1.Location = new Point(12, 412);
            button1.Name = "button1";
            button1.Size = new Size(249, 37);
            button1.TabIndex = 4;
            button1.Text = "Назад";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // ClientsViewForm
            // 
            ClientSize = new Size(1291, 461);
            Controls.Add(button1);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            MinimumSize = new Size(600, 400);
            Name = "ClientsViewForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Список клиентов";
            ((System.ComponentModel.ISupportInitialize)dataGridViewClients).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox3.ResumeLayout(false);
            ResumeLayout(false);
        }

        private System.Windows.Forms.DataGridView dataGridViewClients;
        private GroupBox groupBox1;
        private Button btnDelete;
        private Button btnEdit;
        private Button btnAdd;
        private GroupBox groupBox2;
        private GroupBox groupBox3;
        private Label label1;
        private TextBox txtSearch;
        private Button button1;
    }
}