using Grpc.Core;
using HotelServer.Booking;
using System;
using System.Windows.Forms;
using HotelServer.Client;

namespace HotelClient
{
    public partial class EditBookingForm : Form
    {
        public event Action BookingUpdated;
        private readonly BookingService.BookingServiceClient _bookingClient;
        private readonly ChannelBase _channel;
        private int _selectedClientId;
        private readonly int _bookingId;
        private string _currentStatus;

        public EditBookingForm(ChannelBase channel, Booking booking)
        {
            InitializeComponent();
            _channel = channel;
            _bookingClient = new BookingService.BookingServiceClient(channel);

            if (booking == null)
            {
                MessageBox.Show("Не удалось получить данные бронирования", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                Close();
                return;
            }

            _bookingId = booking.Id;
            _selectedClientId = booking.ClientId;
            _currentStatus = booking.Status;
            // SetupForm(booking);
        }

        //private async void SetupForm(Booking booking)
        //{
        //    // Загружаем данные клиента
        //    try
        //    {
        //        var clientService = new ClientService.ClientServiceClient(_channel);
        //        var clientResponse = await clientService.GetClientAsync(
        //            new GetClientRequest { Id = booking.ClientId });

        //        if (clientResponse.Success)
        //        {
        //            txtCustomerName.Text = $"{clientResponse.LastName} {clientResponse.FirstName}";
        //        }
        //        else
        //        {
        //            txtCustomerName.Text = $"Клиент ID: {booking.ClientId}";
        //        }
        //    }
        //    catch (RpcException ex)
        //    {
        //        txtCustomerName.Text = $"Клиент ID: {booking.ClientId}";
        //    }

        //    // Настройка остальных полей
        //    cmbRoomType.Items.AddRange(new[]
        //    {
        //        "Стандарт (макс. 2 гостя)",
        //        "Люкс (макс. 3 гостя)",
        //        "Семейный (макс. 4 гостя)",
        //        "Делюкс (макс. 2 гостя)"
        //    });
        //    cmbRoomType.SelectedItem = booking.RoomType;

        //    dtpCheckIn.Value = DateTime.Parse(booking.CheckInDate);
        //    dtpCheckOut.Value = DateTime.Parse(booking.CheckOutDate);
        //    numGuest.Value = booking.NumOfGuests;

        //    dtpCheckOut.MinDate = dtpCheckIn.Value.AddDays(1);
        //    numGuest.Minimum = 1;
        //    numGuest.Maximum = 4;
        //}

        //private bool ValidateInputs()
        //{
        //    if (dtpCheckOut.Value <= dtpCheckIn.Value)
        //    {
        //        MessageBox.Show("Дата выезда должна быть позже даты заезда", "Ошибка",
        //            MessageBoxButtons.OK, MessageBoxIcon.Warning);
        //        return false;
        //    }

        //    string selectedRoomType = cmbRoomType.SelectedItem.ToString();
        //    int maxGuests = selectedRoomType switch
        //    {
        //        string s when s.Contains("Стандарт") => 2,
        //        string s when s.Contains("Люкс") => 3,
        //        string s when s.Contains("Семейный") => 4,
        //        string s when s.Contains("Делюкс") => 2,
        //        _ => 2
        //    };

        //    if (numGuest.Value > maxGuests)
        //    {
        //        MessageBox.Show($"Для номера '{selectedRoomType}' максимальное количество гостей: {maxGuests}",
        //            "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        //        return false;
        //    }

        //    return true;
        //}

        //private void dtpCheckIn_ValueChanged(object sender, EventArgs e)
        //{
        //    dtpCheckOut.MinDate = dtpCheckIn.Value.AddDays(1);
        //}

        //private void btnSelectClient_Click(object sender, EventArgs e)
        //{
        //    var selectClientForm = new SelectClientForm(_channel, _selectedClientId);
        //    if (selectClientForm.ShowDialog() == DialogResult.OK)
        //    {
        //        _selectedClientId = selectClientForm.SelectedClientId;
        //        txtCustomerName.Text = selectClientForm.SelectedClientName;
        //    }
        //}

        //private async void btnSave_Click_1(object sender, EventArgs e)
        //{
        //    if (!ValidateInputs()) return;

        //    var request = new UpdateBookingRequest
        //    {
        //        Id = _bookingId,
        //        ClientId = _selectedClientId,
        //        RoomType = cmbRoomType.SelectedItem.ToString(),
        //        CheckInDate = dtpCheckIn.Value.ToString("yyyy-MM-dd"),
        //        CheckOutDate = dtpCheckOut.Value.ToString("yyyy-MM-dd"),
        //        NumOfGuests = (int)numGuest.Value,
        //        Status = _currentStatus // Сохраняем исходный статус
        //    };

        //    try
        //    {
        //        var response = await _bookingClient.UpdateBookingAsync(request);

        //        if (response.Success)
        //        {
        //            MessageBox.Show("Бронирование обновлено", "Успех",
        //                MessageBoxButtons.OK, MessageBoxIcon.Information);
        //            BookingUpdated?.Invoke();
        //            Close();
        //        }
        //        else
        //        {
        //            MessageBox.Show(response.Message, "Ошибка",
        //                MessageBoxButtons.OK, MessageBoxIcon.Error);
        //        }
        //    }
        //    catch (RpcException ex)
        //    {
        //        MessageBox.Show($"Ошибка при обновлении бронирования: {ex.Status.Detail}",
        //            "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //    }
        //}

        private void btnCancel_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }

        private void lblGuests_Click(object sender, EventArgs e)
        {

        }

        private void dtpCheckOut_ValueChanged(object sender, EventArgs e)
        {

        }
    }
}