namespace HotelClient
{
    partial class RepairmanForm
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
            groupBox2 = new GroupBox();
            drvRequests = new DataGridView();
            btnRefresh = new Button();
            btnComplete = new Button();
            groupBox1 = new GroupBox();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)drvRequests).BeginInit();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(drvRequests);
            groupBox2.Font = new Font("Segoe UI", 12F);
            groupBox2.Location = new Point(12, 12);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(860, 438);
            groupBox2.TabIndex = 4;
            groupBox2.TabStop = false;
            groupBox2.Text = "Список доступных заявок";
            // 
            // drvRequests
            // 
            drvRequests.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            drvRequests.Location = new Point(12, 28);
            drvRequests.Name = "drvRequests";
            drvRequests.Size = new Size(842, 404);
            drvRequests.TabIndex = 0;
            // 
            // btnRefresh
            // 
            btnRefresh.Font = new Font("Segoe UI", 11F);
            btnRefresh.Location = new Point(594, 28);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(127, 38);
            btnRefresh.TabIndex = 1;
            btnRefresh.Text = "Обновить";
            btnRefresh.UseVisualStyleBackColor = true;
            btnRefresh.Click += btnRefresh_Click_1;
            // 
            // btnComplete
            // 
            btnComplete.Font = new Font("Segoe UI", 11F);
            btnComplete.Location = new Point(727, 28);
            btnComplete.Name = "btnComplete";
            btnComplete.Size = new Size(127, 38);
            btnComplete.TabIndex = 0;
            btnComplete.Text = "Завершить";
            btnComplete.UseVisualStyleBackColor = true;
            btnComplete.Click += btnComplete_Click_1;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btnRefresh);
            groupBox1.Controls.Add(btnComplete);
            groupBox1.Font = new Font("Segoe UI", 12F);
            groupBox1.Location = new Point(12, 456);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(860, 78);
            groupBox1.TabIndex = 3;
            groupBox1.TabStop = false;
            // 
            // RepairmanForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(884, 546);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Name = "RepairmanForm";
            Text = "Форма инженера";
            groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)drvRequests).EndInit();
            groupBox1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox2;
        private DataGridView drvRequests;
        private Button btnRefresh;
        private Button btnComplete;
        private GroupBox groupBox1;
    }
}