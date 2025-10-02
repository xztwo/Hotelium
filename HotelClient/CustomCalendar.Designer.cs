namespace HotelClient
{
    partial class CustomCalendar
    {
        /// <summary> 
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором компонентов

        /// <summary> 
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            calendarGrid = new DataGridView();
            btnPrev = new Button();
            btnNext = new Button();
            lblMonth = new Label();
            ((System.ComponentModel.ISupportInitialize)calendarGrid).BeginInit();
            SuspendLayout();
            // 
            // calendarGrid
            // 
            calendarGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            calendarGrid.Location = new Point(0, 42);
            calendarGrid.Name = "calendarGrid";
            calendarGrid.ReadOnly = true;
            calendarGrid.RowHeadersVisible = false;
            calendarGrid.Size = new Size(250, 190);
            calendarGrid.TabIndex = 0;
            calendarGrid.CellContentClick += calendarGrid_CellContentClick;
            // 
            // btnPrev
            // 
            btnPrev.Location = new Point(6, 13);
            btnPrev.Name = "btnPrev";
            btnPrev.Size = new Size(75, 23);
            btnPrev.TabIndex = 1;
            btnPrev.Text = "Назад";
            btnPrev.UseVisualStyleBackColor = true;
            btnPrev.Click += btnPrev_Click;
            // 
            // btnNext
            // 
            btnNext.Location = new Point(170, 13);
            btnNext.Name = "btnNext";
            btnNext.Size = new Size(75, 23);
            btnNext.TabIndex = 2;
            btnNext.Text = "Вперед";
            btnNext.UseVisualStyleBackColor = true;
            btnNext.Click += btnNext_Click;
            // 
            // lblMonth
            // 
            lblMonth.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lblMonth.Location = new Point(81, 16);
            lblMonth.Name = "lblMonth";
            lblMonth.Size = new Size(88, 15);
            lblMonth.TabIndex = 3;
            lblMonth.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // CustomCalendar
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(lblMonth);
            Controls.Add(btnPrev);
            Controls.Add(btnNext);
            Controls.Add(calendarGrid);
            Name = "CustomCalendar";
            Size = new Size(251, 233);
            ((System.ComponentModel.ISupportInitialize)calendarGrid).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView calendarGrid;
        private Button btnPrev;
        private Button btnNext;
        private Label lblMonth;
    }
}
