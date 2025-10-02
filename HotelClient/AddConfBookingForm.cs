using System;
using System.Windows.Forms;
using Grpc.Core;
using HotelServer.Booking;
using HotelServer.Client;
using HotelServer.Cmn;

namespace HotelClient
{
    public partial class AddConfBookingForm : Form
    {
        private readonly ChannelBase _bookingChannel;
        private readonly ChannelBase _clientChannel;
        private readonly ConferenceRoomService.ConferenceRoomServiceClient _confService;
        private readonly ClientService.ClientServiceClient _clientService;

        private int _selectedClientId;
        public event Action? BookingCreated;

        public AddConfBookingForm(ChannelBase bookingChannel, ChannelBase clientChannel)
        {
            InitializeComponent();
            _bookingChannel = bookingChannel;
            _clientChannel = clientChannel;
            _confService = new ConferenceRoomService.ConferenceRoomServiceClient(_bookingChannel);
            _clientService = new ClientService.ClientServiceClient(_clientChannel);

            SetupDateTimePickers();
            SetupGuestsComboBox();
        }

        private void SetupDateTimePickers()
        {
            dtpStart.Format = DateTimePickerFormat.Custom;
            dtpStart.CustomFormat = "dd.MM.yyyy HH:mm";
            dtpStart.ShowUpDown = true;
            dtpStart.Value = DateTime.Now.AddHours(1).Date.AddHours(DateTime.Now.Hour + 1);

            dtpEnd.Format = DateTimePickerFormat.Custom;
            dtpEnd.CustomFormat = "dd.MM.yyyy HH:mm";
            dtpEnd.ShowUpDown = true;
            dtpEnd.Value = dtpStart.Value.AddHours(2);
        }

        private void SetupGuestsComboBox()
        {
            cmbGuests.Items.Clear();
            for (int i = 1; i <= 50; i++)
            {
                cmbGuests.Items.Add(i);
            }
            cmbGuests.SelectedIndex = 4;
        }

        private void btnClient_Click(object sender, EventArgs e)
        {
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
                // Конвертируем в UTC перед отправкой
                var startTimeUtc = dtpStart.Value.ToUniversalTime();
                var endTimeUtc = dtpEnd.Value.ToUniversalTime();

                var availabilityResponse = await _confService.CheckAvailabilityAsync(
                    new CheckAvailabilityRequest
                    {
                        StartTime = startTimeUtc.ToString("o"), // ISO 8601 format
                        EndTime = endTimeUtc.ToString("o")
                    });

                if (!availabilityResponse.IsAvailable)
                {
                    MessageBox.Show(availabilityResponse.Message, "Зал занят",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var response = await _confService.CreateConferenceBookingAsync(
                    new CreateConferenceBookingRequest
                    {
                        ClientId = _selectedClientId,
                        StartTime = startTimeUtc.ToString("o"),
                        EndTime = endTimeUtc.ToString("o"),
                        GuestsCount = (int)cmbGuests.SelectedItem,
                        Notes = txtNotes.Text
                    });

                if (response.Success)
                {
                    MessageBox.Show("Конференц-зал успешно забронирован!", "Успех",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    BookingCreated?.Invoke();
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

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Close();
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
                MessageBox.Show("Нельзя забронировать зал на прошедшее время", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void dtpCheckIn_ValueChanged(object sender, EventArgs e)
        {
            // Автоматически устанавливаем время окончания +2 часа от начала
            if (dtpEnd.Value < dtpStart.Value.AddHours(1))
            {
                dtpEnd.Value = dtpStart.Value.AddHours(2);
            }
        }
    }
}
