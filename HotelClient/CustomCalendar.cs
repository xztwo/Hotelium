using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HotelClient
{
    public partial class CustomCalendar : UserControl
    {
        public event Action<DateTime> DateSelected;

        private List<DateTime> _bookedDates = new();
        private int _year;
        private int _month;

        public CustomCalendar()
        {
            InitializeComponent();
            SetupGrid();
            LayoutControls();
            SetMonth(DateTime.Today.Year, DateTime.Today.Month);
        }

        public void LayoutControls()
        {
            lblMonth.AutoSize = true;
        }


        public void SetBookedDates(List<DateTime> bookedDates)
        {
            _bookedDates = bookedDates;
            RenderCalendar(_year, _month);
        }

        public void SetMonth(int year, int month)
        {
            _year = year;
            _month = month;
            lblMonth.Text = $"{new DateTime(year, month, 1).ToString("MMMM yyyy")}";
            RenderCalendar(year, month);
        }

        private void SetupGrid()
        {
            calendarGrid.Columns.Clear();
            string[] days = { "Пн", "Вт", "Ср", "Чт", "Пт", "Сб", "Вс" };

            foreach (string day in days)
            {
                calendarGrid.Columns.Add(day, day);
                calendarGrid.Columns[^1].Width = 35;
            }

            calendarGrid.AllowUserToAddRows = false;
            calendarGrid.AllowUserToResizeRows = false;
            calendarGrid.AllowUserToResizeColumns = false;
            calendarGrid.SelectionMode = DataGridViewSelectionMode.CellSelect;
            calendarGrid.MultiSelect = false;

            calendarGrid.CellClick += CalendarGrid_CellClick;
        }

        private void RenderCalendar(int year, int month)
        {
            calendarGrid.Rows.Clear();

            var firstDay = new DateTime(year, month, 1);
            int startDay = ((int)firstDay.DayOfWeek + 6) % 7; // Пн=0
            int daysInMonth = DateTime.DaysInMonth(year, month);
            int totalCells = startDay + daysInMonth;
            int rows = (int)Math.Ceiling(totalCells / 7.0);

            for (int i = 0; i < rows; i++)
                calendarGrid.Rows.Add();

            int dayCounter = 1;
            for (int cellIndex = startDay; dayCounter <= daysInMonth; cellIndex++, dayCounter++)
            {
                int row = cellIndex / 7;
                int col = cellIndex % 7;

                var date = new DateTime(year, month, dayCounter);
                var gridCell = calendarGrid.Rows[row].Cells[col];
                gridCell.Value = dayCounter.ToString();

                if (_bookedDates.Contains(date.Date))
                {
                    gridCell.Style.BackColor = Color.LightCoral;
                    gridCell.ToolTipText = "Занято";
                }
                else
                {
                    gridCell.Style.BackColor = Color.LightGreen;
                    gridCell.ToolTipText = "Свободно";
                }
            }

        }

        private void CalendarGrid_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            var value = calendarGrid.Rows[e.RowIndex].Cells[e.ColumnIndex].Value;
            if (value == null) return;

            int day = int.Parse(value.ToString());
            var selectedDate = new DateTime(_year, _month, day);

            if (_bookedDates.Contains(selectedDate))
            {
                MessageBox.Show("Эта дата занята!", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DateSelected?.Invoke(selectedDate);
        }

        private void calendarGrid_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnPrev_Click(object sender, EventArgs e)
        {
            if (_month == 1)
            {
                _month = 12;
                _year--;
            }
            else
            {
                _month--;
            }
            SetMonth(_year, _month);
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            if (_month == 12)
            {
                _month = 1;
                _year++;
            }
            else
            {
                _month++;
            }
            SetMonth(_year, _month);
        }
    }
}