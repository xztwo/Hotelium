using System;
using System.Data;
using System.Windows.Forms;
using Grpc.Core;
using HotelServer.Booking;
using HotelServer.Cmn;

namespace HotelClient
{
    public partial class BookingConfForm : Form
    {
        private readonly ChannelBase _bookingChannel;
        private readonly ChannelBase _clientChannel;
        private readonly ConferenceRoomService.ConferenceRoomServiceClient _confService;
        private DataTable _bookingsTable;

        public BookingConfForm(ChannelBase bookingChannel, ChannelBase clientChannel)
        {
            InitializeComponent();
            _bookingChannel = bookingChannel;
            _clientChannel = clientChannel;
            _confService = new ConferenceRoomService.ConferenceRoomServiceClient(_bookingChannel);
            _bookingsTable = new DataTable();

            ConfigureDataGridView();
            LoadBookings();
        }

        private void ConfigureDataGridView()
        {
            dgvConf.AutoGenerateColumns = false;
            dgvConf.AllowUserToAddRows = false;
            dgvConf.AllowUserToDeleteRows = false;
            dgvConf.ReadOnly = true;
            dgvConf.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvConf.MultiSelect = false;

            // Отключаем автоматическое изменение размеров
            dgvConf.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
            dgvConf.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;

            // Настройка столбцов
            var columns = new[]
            {
                new DataGridViewTextBoxColumn {
                    Name = "ClientName",
                    HeaderText = "Клиент",
                    DataPropertyName = "ClientName",
                    Width = 200, // Фиксированная ширина
                    DefaultCellStyle = new DataGridViewCellStyle {
                        WrapMode = DataGridViewTriState.True
                    }
                },
                new DataGridViewTextBoxColumn {
                    Name = "StartTime",
                    HeaderText = "Начало",
                    DataPropertyName = "StartTime",
                    Width = 120,
                    DefaultCellStyle = new DataGridViewCellStyle {
                        Alignment = DataGridViewContentAlignment.MiddleCenter
                    }
                },
                new DataGridViewTextBoxColumn {
                    Name = "EndTime",
                    HeaderText = "Окончание",
                    DataPropertyName = "EndTime",
                    Width = 120,
                    DefaultCellStyle = new DataGridViewCellStyle {
                        Alignment = DataGridViewContentAlignment.MiddleCenter
                    }
                },
                new DataGridViewTextBoxColumn {
                    Name = "GuestsCount",
                    HeaderText = "Гостей",
                    DataPropertyName = "GuestsCount",
                    Width = 50,
                    DefaultCellStyle = new DataGridViewCellStyle {
                        Alignment = DataGridViewContentAlignment.MiddleCenter
                    }
                },
                new DataGridViewTextBoxColumn {
                    Name = "Status",
                    HeaderText = "Статус",
                    DataPropertyName = "Status",
                    Width = 100,
                    DefaultCellStyle = new DataGridViewCellStyle {
                        Alignment = DataGridViewContentAlignment.MiddleCenter
                    }
                },
                new DataGridViewTextBoxColumn {
                    Name = "Notes",
                    HeaderText = "Примечания",
                    DataPropertyName = "Notes",
                    Width = 250, // Фиксированная ширина
                    DefaultCellStyle = new DataGridViewCellStyle {
                        WrapMode = DataGridViewTriState.True
                    }
                },
                new DataGridViewTextBoxColumn {
                    Name = "CreatedAt",
                    HeaderText = "Создано",
                    DataPropertyName = "CreatedAt",
                    Width = 120,
                    DefaultCellStyle = new DataGridViewCellStyle {
                        Alignment = DataGridViewContentAlignment.MiddleCenter
                    }
                },
                new DataGridViewTextBoxColumn {
                    Name = "Id",
                    HeaderText = "ID",
                    DataPropertyName = "Id",
                    Visible = false
                }
            };

            dgvConf.Columns.Clear();
            dgvConf.Columns.AddRange(columns);

            // Включаем перенос текста
            dgvConf.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            dgvConf.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dgvConf.RowTemplate.Height = 40;

            // Включаем перенос текста и авто-высоту строк
            dgvConf.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            dgvConf.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

            // Принудительно обновляем высоту строк после загрузки данных
            dgvConf.DataBindingComplete += (s, e) =>
            {
                dgvConf.AutoResizeRows(DataGridViewAutoSizeRowsMode.AllCells);
            };
        }

        private async void LoadBookings()
        {
            try
            {
                var response = await _confService.GetConferenceBookingsAsync(
                    new GetConferenceBookingsRequest { StatusFilter = "All" });

                _bookingsTable = new DataTable();
                _bookingsTable.Columns.Add("Id", typeof(int));
                _bookingsTable.Columns.Add("ClientName", typeof(string));
                _bookingsTable.Columns.Add("StartTime", typeof(string));
                _bookingsTable.Columns.Add("EndTime", typeof(string));
                _bookingsTable.Columns.Add("GuestsCount", typeof(int));
                _bookingsTable.Columns.Add("Status", typeof(string)); // Храним английское значение
                _bookingsTable.Columns.Add("DisplayStatus", typeof(string)); // Добавляем столбец для отображения
                _bookingsTable.Columns.Add("Notes", typeof(string));
                _bookingsTable.Columns.Add("CreatedAt", typeof(string));

                foreach (var booking in response.Bookings)
                {
                    _bookingsTable.Rows.Add(
                        booking.Id,
                        booking.ClientName,
                        FormatDateTime(booking.StartTime),
                        FormatDateTime(booking.EndTime),
                        booking.GuestsCount,
                        booking.Status, // Оригинальный статус (англ.)
                        GetStatusDisplayName(booking.Status), // Локализованный статус
                        booking.Notes,
                        FormatDateTime(booking.CreatedAt));
                }

                // Связываем столбец Status с DisplayStatus для отображения
                dgvConf.Columns["Status"].DataPropertyName = "DisplayStatus";
                dgvConf.DataSource = _bookingsTable;

                // Обновляем кнопки
                UpdateButtonStates();
            }
            catch (RpcException ex)
            {
                MessageBox.Show($"Ошибка загрузки бронирований: {ex.Status.Detail}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string FormatDateTime(string isoDateTime)
        {
            if (DateTime.TryParse(isoDateTime, out var dateTime))
            {
                return dateTime.ToLocalTime().ToString("g");
            }
            return isoDateTime;
        }

        private string GetStatusDisplayName(string status)
        {
            return status switch
            {
                "Active" => "Активно",
                "Canceled" => "Отменено",
                "Completed" => "Завершено",
                _ => status
            };
        }

        private void UpdateButtonStates()
        {
            var hasSelection = dgvConf.SelectedRows.Count > 0;
            if (!hasSelection) return;

            // Получаем оригинальный статус (английский) из DataTable
            var selectedRowIndex = dgvConf.SelectedRows[0].Index;
            var status = _bookingsTable.Rows[selectedRowIndex]["Status"].ToString();
            var isActive = status == "Active";

            btnEdit.Enabled = hasSelection;
            btnDelete.Enabled = hasSelection;
            btnCancel.Enabled = hasSelection && isActive;
            btnEnd.Enabled = hasSelection && isActive;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            var addForm = new AddConfBookingForm(_bookingChannel, _clientChannel);
            addForm.BookingCreated += () => LoadBookings();
            addForm.ShowDialog();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvConf.SelectedRows.Count == 0) return;

            var bookingId = (int)dgvConf.SelectedRows[0].Cells["Id"].Value;
            var editForm = new EditConfBookingForm(_bookingChannel, _clientChannel, bookingId);
            editForm.BookingUpdated += () => LoadBookings();
            editForm.ShowDialog();
        }

        private async void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvConf.SelectedRows.Count == 0) return;

            var bookingId = (int)dgvConf.SelectedRows[0].Cells["Id"].Value;
            var clientName = dgvConf.SelectedRows[0].Cells["ClientName"].Value.ToString();
            var startTime = dgvConf.SelectedRows[0].Cells["StartTime"].Value.ToString();

            if (MessageBox.Show($"Удалить бронирование для {clientName} на {startTime}?",
                "Подтверждение удаления", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    // Используем метод для физического удаления
                    var response = await _confService.DeleteConferenceBookingAsync(
                        new DeleteConferenceBookingRequest { Id = bookingId });

                    if (response.Success)
                    {
                        MessageBox.Show("Бронирование удалено", "Успех",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadBookings();
                    }
                    else
                    {
                        MessageBox.Show(response.Message, "Ошибка",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (RpcException ex)
                {
                    MessageBox.Show($"Ошибка удаления: {ex.Status.Detail}",
                        "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Close();
        }

        private async void btnCancel_Click(object sender, EventArgs e)
        {
            if (dgvConf.SelectedRows.Count == 0) return;

            var bookingId = (int)dgvConf.SelectedRows[0].Cells["Id"].Value;
            await UpdateBookingStatus(bookingId, "Canceled", "Отменено");
        }

        private async void btnEnd_Click(object sender, EventArgs e)
        {
            if (dgvConf.SelectedRows.Count == 0) return;
            var bookingId = (int)dgvConf.SelectedRows[0].Cells["Id"].Value;

            try
            {
                // Используем метод для завершения (изменение статуса)
                var response = await _confService.CompleteConferenceBookingAsync(
                    new CompleteConferenceBookingRequest { Id = bookingId });

                if (response.Success)
                {
                    MessageBox.Show("Бронирование завершено", "Успех",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadBookings();
                }
                else
                {
                    MessageBox.Show(response.Message, "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (RpcException ex)
            {
                MessageBox.Show($"Ошибка завершения бронирования: {ex.Status.Detail}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task UpdateBookingStatus(int bookingId, string newStatus, string displayStatus)
        {
            try
            {
                var response = await _confService.CancelConferenceBookingAsync(
                    new CancelConferenceBookingRequest { Id = bookingId });

                if (response.Success)
                {
                    MessageBox.Show($"Статус бронирования изменен на '{displayStatus}'",
                        "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadBookings();
                }
                else
                {
                    MessageBox.Show(response.Message, "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (RpcException ex)
            {
                MessageBox.Show($"Ошибка изменения статуса: {ex.Status.Detail}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvConf_SelectionChanged(object sender, EventArgs e)
        {
            UpdateButtonStates();
        }
    }
}