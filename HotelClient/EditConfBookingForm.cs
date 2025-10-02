using System;
using System.Windows.Forms;
using Grpc.Core;
using HotelServer.Booking;
using HotelServer.Client;
using HotelServer.Cmn;

namespace HotelClient
{
    public partial class EditConfBookingForm : Form
    {
        private readonly ChannelBase _bookingChannel;
        private readonly ChannelBase _clientChannel;
        private readonly ConferenceRoomService.ConferenceRoomServiceClient _confService;
        private readonly int _bookingId;

        private int _selectedClientId;
        private bool _isActiveBooking = true;
        public event Action? BookingUpdated;

        public EditConfBookingForm(ChannelBase bookingChannel, ChannelBase clientChannel, int bookingId)
        {
            InitializeComponent();
            _bookingChannel = bookingChannel;
            _clientChannel = clientChannel;
            _bookingId = bookingId;
            _confService = new ConferenceRoomService.ConferenceRoomServiceClient(_bookingChannel);

            SetupDateTimePickers();
            SetupGuestsComboBox();
            LoadBookingData();
        }

        private async void LoadBookingData()
        {
            try
            {
                // Загрузка данных бронирования
                var bookingResponse = await _confService.GetConferenceBookingAsync(
                    new GetConferenceBookingRequest { Id = _bookingId });

                if (!bookingResponse.Success)
                {
                    MessageBox.Show(bookingResponse.Message, "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    this.Close();
                    return;
                }

                var booking = bookingResponse.Booking;

                // Загрузка данных клиента
                var clientResponse = await new ClientService.ClientServiceClient(_clientChannel)
                    .GetClientAsync(new GetClientRequest { Id = booking.ClientId });

                if (!clientResponse.Success)
                {
                    MessageBox.Show("Ошибка загрузки данных клиента", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Заполнение полей
                _selectedClientId = booking.ClientId;
                txtClient.Text = clientResponse.FullName;

                if (DateTime.TryParse(booking.StartTime, out var startTime))
                    dtpStart.Value = startTime.ToLocalTime();

                if (DateTime.TryParse(booking.EndTime, out var endTime))
                    dtpEnd.Value = endTime.ToLocalTime();

                cmbGuests.SelectedItem = booking.GuestsCount;
                txtNotes.Text = booking.Notes;

                // Проверяем статус бронирования
                _isActiveBooking = booking.Status == "Active";

                // Для отмененных/завершенных бронирований блокируем редактирование
                if (!_isActiveBooking)
                {
                    dtpStart.Enabled = false;
                    dtpEnd.Enabled = false;
                    cmbGuests.Enabled = false;
                    txtNotes.ReadOnly = true;
                    btnClient.Enabled = false;
                    lblStatus.Text = $"Статус: {GetStatusDisplayName(booking.Status)}";
                    lblStatus.Visible = true;
                }
            }
            catch (RpcException ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Status.Detail}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
            }
        }

        private void SetupDateTimePickers()
        {
            dtpStart.Format = DateTimePickerFormat.Custom;
            dtpStart.CustomFormat = "dd.MM.yyyy HH:mm";
            dtpStart.ShowUpDown = true;

            dtpEnd.Format = DateTimePickerFormat.Custom;
            dtpEnd.CustomFormat = "dd.MM.yyyy HH:mm";
            dtpEnd.ShowUpDown = true;
        }

        private void SetupGuestsComboBox()
        {
            cmbGuests.Items.Clear();
            for (int i = 1; i <= 50; i++)
            {
                cmbGuests.Items.Add(i);
            }
        }

        private bool ValidateInputs()
        {
            if (_selectedClientId == 0)
            {
                MessageBox.Show("Выберите клиента", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (dtpStart.Value >= dtpEnd.Value)
            {
                MessageBox.Show("Дата окончания должна быть позже даты начала", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if ((dtpEnd.Value - dtpStart.Value).TotalHours > 8)
            {
                MessageBox.Show("Максимальное время бронирования - 8 часов", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (dtpStart.Value < DateTime.Now)
            {
                MessageBox.Show("Нельзя изменить бронирование на прошедшее время", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void dtpStart_ValueChanged(object sender, EventArgs e)
        {
            if (dtpEnd.Value < dtpStart.Value.AddHours(1))
            {
                dtpEnd.Value = dtpStart.Value.AddHours(2);
            }
        }

        private string GetStatusDisplayName(string status)
        {
            return status switch
            {
                "Active" => "Активно",
                "Cancelled" => "Отменено",
                "Completed" => "Завершено",
                _ => status
            };
        }

        private async void btnClient_Click(object sender, EventArgs e)
        {
            if (!_isActiveBooking) return;

            var clientsForm = new ClientsViewForm(_clientChannel) { IsSelectionMode = true };
            if (clientsForm.ShowDialog() == DialogResult.OK)
            {
                txtClient.Text = clientsForm.SelectedClientName;
                _selectedClientId = clientsForm.SelectedClientId;
            }
        }

        private async void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs())
                return;

            try
            {
                // Проверка доступности зала (исключая текущее бронирование)
                var availabilityResponse = await _confService.CheckAvailabilityAsync(
                    new CheckAvailabilityRequest
                    {
                        StartTime = dtpStart.Value.ToUniversalTime().ToString("o"),
                        EndTime = dtpEnd.Value.ToUniversalTime().ToString("o"),
                        ExcludeBookingId = _bookingId
                    });

                if (!availabilityResponse.IsAvailable)
                {
                    MessageBox.Show(availabilityResponse.Message, "Зал занят",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Обновление бронирования
                var response = await _confService.UpdateConferenceBookingAsync(
                    new UpdateConferenceBookingRequest
                    {
                        Id = _bookingId,
                        ClientId = _selectedClientId, // Добавляем обновление клиента
                        StartTime = dtpStart.Value.ToUniversalTime().ToString("o"),
                        EndTime = dtpEnd.Value.ToUniversalTime().ToString("o"),
                        GuestsCount = (int)cmbGuests.SelectedItem,
                        Notes = txtNotes.Text
                    });

                if (response.Success)
                {
                    MessageBox.Show("Бронирование успешно обновлено!", "Успех",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    BookingUpdated?.Invoke();
                    this.Close();
                }
                else
                {
                    MessageBox.Show(response.Message, "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (RpcException ex)
            {
                MessageBox.Show($"Ошибка связи с сервером: {ex.Status.Detail}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click_1(object sender, EventArgs e)
        {
            Close();
        }
    }
}