namespace HotelClient
{
    partial class AdminMenuForm  // Здесь уже есть partial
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
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            button4 = new Button();
            label2 = new Label();
            label3 = new Label();
            button5 = new Button();
            button6 = new Button();
            SuspendLayout();
            // 
            // button1
            // 
            button1.Font = new Font("Segoe UI", 11F);
            button1.Location = new Point(90, 93);
            button1.Name = "button1";
            button1.Size = new Size(125, 56);
            button1.TabIndex = 0;
            button1.Text = "Клиенты";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.Font = new Font("Segoe UI", 11F);
            button2.Location = new Point(415, 93);
            button2.Name = "button2";
            button2.Size = new Size(125, 56);
            button2.TabIndex = 1;
            button2.Text = "Бронирования номеров";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // button3
            // 
            button3.Font = new Font("Segoe UI", 11F);
            button3.Location = new Point(251, 93);
            button3.Name = "button3";
            button3.Size = new Size(125, 56);
            button3.TabIndex = 2;
            button3.Text = "Размещения";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // button4
            // 
            button4.Font = new Font("Segoe UI", 11F);
            button4.Location = new Point(90, 201);
            button4.Name = "button4";
            button4.Size = new Size(125, 56);
            button4.TabIndex = 3;
            button4.Text = "Услуги";
            button4.UseVisualStyleBackColor = true;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 14F);
            label2.Location = new Point(216, 9);
            label2.Name = "label2";
            label2.Size = new Size(214, 25);
            label2.TabIndex = 18;
            label2.Text = "Меню администратора";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 11F);
            label3.Location = new Point(12, 338);
            label3.Name = "label3";
            label3.Size = new Size(53, 20);
            label3.TabIndex = 19;
            label3.Text = "Выйти";
            label3.Click += label3_Click;
            // 
            // button5
            // 
            button5.Font = new Font("Segoe UI", 11F);
            button5.Location = new Point(251, 201);
            button5.Name = "button5";
            button5.Size = new Size(125, 56);
            button5.TabIndex = 20;
            button5.Text = "Бронирования конф-зала";
            button5.UseVisualStyleBackColor = true;
            button5.Click += button5_Click;
            // 
            // button6
            // 
            button6.Font = new Font("Segoe UI", 11F);
            button6.Location = new Point(415, 201);
            button6.Name = "button6";
            button6.Size = new Size(125, 56);
            button6.TabIndex = 21;
            button6.Text = "Оплата";
            button6.UseVisualStyleBackColor = true;
            // 
            // AdminMenuForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(632, 367);
            Controls.Add(button6);
            Controls.Add(button5);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(button4);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(button1);
            Name = "AdminMenuForm";
            Text = "Меню администратора";
            ResumeLayout(false);
            PerformLayout();
        }

        private Button button1;
        private Button button2;
        private Button button3;
        private Button button4;
        private Button button5;
        private Button button6;
        private Label label2;
        private Label label3;
    }
}