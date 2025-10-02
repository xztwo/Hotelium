namespace HotelClient
{
    partial class EditRoomForm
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
            button2 = new Button();
            button1 = new Button();
            numericUpDown2 = new NumericUpDown();
            label4 = new Label();
            comboBox1 = new ComboBox();
            label3 = new Label();
            numericUpDown1 = new NumericUpDown();
            label2 = new Label();
            ((System.ComponentModel.ISupportInitialize)numericUpDown2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).BeginInit();
            SuspendLayout();
            // 
            // button2
            // 
            button2.Font = new Font("Segoe UI", 11F);
            button2.Location = new Point(318, 109);
            button2.Name = "button2";
            button2.Size = new Size(108, 28);
            button2.TabIndex = 16;
            button2.Text = "Отмена";
            button2.UseVisualStyleBackColor = true;
            // 
            // button1
            // 
            button1.Font = new Font("Segoe UI", 11F);
            button1.Location = new Point(432, 109);
            button1.Name = "button1";
            button1.Size = new Size(108, 28);
            button1.TabIndex = 15;
            button1.Text = "Изменить";
            button1.UseVisualStyleBackColor = true;
            // 
            // numericUpDown2
            // 
            numericUpDown2.Font = new Font("Segoe UI", 11F);
            numericUpDown2.Location = new Point(185, 74);
            numericUpDown2.Name = "numericUpDown2";
            numericUpDown2.Size = new Size(355, 27);
            numericUpDown2.TabIndex = 14;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 11F);
            label4.Location = new Point(12, 76);
            label4.Name = "label4";
            label4.Size = new Size(158, 20);
            label4.TabIndex = 13;
            label4.Text = "Вместимость номера";
            // 
            // comboBox1
            // 
            comboBox1.Font = new Font("Segoe UI", 11F);
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(185, 40);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(355, 28);
            comboBox1.TabIndex = 12;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 11F);
            label3.Location = new Point(12, 43);
            label3.Name = "label3";
            label3.Size = new Size(93, 20);
            label3.TabIndex = 11;
            label3.Text = "Тип номера";
            // 
            // numericUpDown1
            // 
            numericUpDown1.Font = new Font("Segoe UI", 11F);
            numericUpDown1.Location = new Point(185, 7);
            numericUpDown1.Name = "numericUpDown1";
            numericUpDown1.Size = new Size(355, 27);
            numericUpDown1.TabIndex = 10;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 11F);
            label2.Location = new Point(12, 9);
            label2.Name = "label2";
            label2.Size = new Size(122, 20);
            label2.TabIndex = 9;
            label2.Text = "Номер комнаты";
            // 
            // EditRoomForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(552, 149);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(numericUpDown2);
            Controls.Add(label4);
            Controls.Add(comboBox1);
            Controls.Add(label3);
            Controls.Add(numericUpDown1);
            Controls.Add(label2);
            Name = "EditRoomForm";
            Text = "Изменение номера";
            ((System.ComponentModel.ISupportInitialize)numericUpDown2).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button2;
        private Button button1;
        private NumericUpDown numericUpDown2;
        private Label label4;
        private ComboBox comboBox1;
        private Label label3;
        private NumericUpDown numericUpDown1;
        private Label label2;
    }
}