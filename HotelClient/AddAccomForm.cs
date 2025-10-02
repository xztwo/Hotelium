using Grpc.Core;
using HotelServer.Accommodation;
using HotelServer.Booking;
using HotelServer.Client;
using HotelServer.RoomControl;
using Google.Protobuf.WellKnownTypes;
using System;
using System.Windows.Forms;

namespace HotelClient
{
    public partial class AddAccomForm : Form
    {
        public event Action AccomAdded;
        private readonly AccommodationService.AccommodationServiceClient _accomClient;
        private readonly BookingService.BookingServiceClient _bookingClient;
        private readonly ClientService.ClientServiceClient _clientService;
        private readonly RoomService.RoomServiceClient _roomService;
        private readonly int _bookingId;

        public AddAccomForm(ChannelBase accomChannel, int bookingId)
        {
            InitializeComponent();
            _bookingId = bookingId;

            // Используем разные каналы для разных сервисов
            _accomClient = new AccommodationService.AccommodationServiceClient(accomChannel);
            _bookingClient = new BookingService.BookingServiceClient(ChannelManager.GetChannel("Booking"));
            _clientService = new ClientService.ClientServiceClient(ChannelManager.GetChannel("Client"));
            _roomService = new RoomService.RoomServiceClient(ChannelManager.GetChannel("RoomControl"));

            LoadBookingData();
            SetupForm();

            // Добавьте обработчики событий
            dtpCheckIn.ValueChanged += RecalculateCost;
            dtpPlannedCheckOut.ValueChanged += RecalculateCost;
            cmbTypeRoom.SelectedIndexChanged += RecalculateCost;
        }

        private async void LoadBookingData()
        {
            try
            {
                // Временно снимаем ограничения DateTimePicker
                dtpCheckIn.MinDate = DateTime.MinValue;
                dtpPlannedCheckOut.MinDate = DateTime.MinValue;

                // 1. Загружаем данные бронирования
                var bookingResponse = await _bookingClient.GetBookingAsync(
                    new GetBookingRequest { Id = _bookingId });

                if (!bookingResponse.Success)
                {
                    MessageBox.Show(bookingResponse.Message);
                    Close();
                    return;
                }

                var booking = bookingResponse.Booking;
                var checkInDate = DateTime.Parse(booking.CheckInDate);
                var checkOutDate = DateTime.Parse(booking.CheckOutDate);

                // 2. Устанавливаем новые ограничения перед присвоением значений
                dtpCheckIn.MinDate = DateTime.Today;
                dtpCheckIn.MaxDate = DateTime.MaxValue;
                dtpPlannedCheckOut.MinDate = checkInDate.AddDays(1);
                dtpPlannedCheckOut.MaxDate = DateTime.MaxValue;

                // 3. Теперь безопасно устанавливаем значения
                dtpCheckIn.Value = checkInDate;
                dtpPlannedCheckOut.Value = checkOutDate;

                // Остальной код без изменений...
                numOfGuests.Value = booking.NumOfGuests;

                // Выбираем тип комнаты
                var roomType = booking.RoomType.Split(' ')[0];
                cmbTypeRoom.SelectedItem = cmbTypeRoom.Items.Cast<string>()
                    .FirstOrDefault(item => item.StartsWith(roomType));

                // Получаем данные комнаты
                var roomResponse = await _roomService.GetAllRoomsAsync(new HotelServer.Cmn.Empty());
                var room = roomResponse.Rooms.FirstOrDefault(r => r.Id == booking.RoomId);
                txtRoomNumber.Text = room?.RoomNumber ?? "Номер не найден";

                // Загружаем данные клиента
                var clientResponse = await _clientService.GetClientAsync(
                    new GetClientRequest { Id = booking.ClientId });

                if (clientResponse != null)
                {
                    txtLastName.Text = clientResponse.LastName ?? string.Empty;
                    txtFirstName.Text = clientResponse.FirstName ?? string.Empty;
                    txtPatronymic.Text = clientResponse.MiddleName ?? string.Empty;
                    maskedTxtNumber.Text = clientResponse.Phone ?? string.Empty;
                    txtSeries.Text = clientResponse.PassportSeries ?? string.Empty;
                    txtNumber.Text = clientResponse.PassportNumber ?? string.Empty;
                    txtEmail.Text = clientResponse.Email ?? string.Empty;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}");
                Close();
            }
        }

        private void SetupForm()
        {
            // Настройка ComboBox с типами номеров
            cmbTypeRoom.Items.AddRange(new[]
            {
                "Стандарт (макс. 3 гостя)",
                "Люкс (макс. 4 гостя)",
                "Семейный (макс. 7 гостей)",
                "Делюкс (макс. 4 гостя)"
            });

            // Первоначальная настройка DateTimePicker
            dtpCheckIn.MinDate = DateTime.Today;
            dtpCheckIn.MaxDate = DateTime.MaxValue;
            dtpPlannedCheckOut.MinDate = DateTime.Today.AddDays(1);
            dtpPlannedCheckOut.MaxDate = DateTime.MaxValue;

            // Настройка Label для стоимости
            lblRoomCost = new Label
            {
                Location = new System.Drawing.Point(20, 350),
                Size = new System.Drawing.Size(250, 20),
                Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold),
                Text = "Стоимость проживания: 0 руб."
            };
            this.Controls.Add(lblRoomCost);
        }

        private async void RecalculateCost(object sender, EventArgs e)
        {
            try
            {
                if (cmbTypeRoom.SelectedIndex == -1 || string.IsNullOrWhiteSpace(txtRoomNumber.Text))
                    return;

                // Получаем данные комнаты из БД
                var roomResponse = await _roomService.GetAllRoomsAsync(new HotelServer.Cmn.Empty());
                var room = roomResponse.Rooms.FirstOrDefault(r => r.RoomNumber == txtRoomNumber.Text);

                if (room == null)
                {
                    lblRoomCost.Text = "Номер не найден";
                    return;
                }

                // Получаем цену из БД
                decimal basePricePerNight = Convert.ToDecimal(room.PricePerNight);
                int nights = (dtpPlannedCheckOut.Value - dtpCheckIn.Value).Days;
                decimal roomCost = basePricePerNight * nights;

                // Обновляем UI
                lblRoomCost.Text = $"Стоимость проживания: {roomCost.ToString("C")} за {nights} ночей";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка расчета стоимости: {ex.Message}");
            }
        }

        private bool ValidateInputs()
        {
            if (cmbTypeRoom.SelectedIndex == -1)
            {
                MessageBox.Show("Выберите тип номера");
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtRoomNumber.Text))
            {
                MessageBox.Show("Номер комнаты не указан");
                return false;
            }

            if (dtpPlannedCheckOut.Value <= dtpCheckIn.Value)
            {
                MessageBox.Show("Дата выезда должна быть позже даты заезда");
                return false;
            }

            return true;
        }

        private async void btnCreate_Click_1(object sender, EventArgs e)
        {
            if (!ValidateInputs()) return;

            try
            {
                var roomNumber = txtRoomNumber.Text;
                var roomResponse = await _roomService.GetAllRoomsAsync(new HotelServer.Cmn.Empty());
                var room = roomResponse.Rooms.FirstOrDefault(r => r.RoomNumber == roomNumber);

                if (room == null)
                {
                    MessageBox.Show($"Комната с номером {roomNumber} не найдена");
                    return;
                }

                var booking = (await _bookingClient.GetBookingAsync(new GetBookingRequest { Id = _bookingId })).Booking;
                int nights = (dtpPlannedCheckOut.Value - dtpCheckIn.Value).Days;

                // Получаем цену из БД
                decimal basePricePerNight = Convert.ToDecimal(room.PricePerNight);
                decimal roomCost = basePricePerNight * nights;

                var request = new CreateAccommodationRequest
                {
                    BookingId = _bookingId,
                    RoomId = room.Id,
                    CheckInDate = Timestamp.FromDateTime(dtpCheckIn.Value.ToUniversalTime()),
                    PlannedCheckOutDate = Timestamp.FromDateTime(dtpPlannedCheckOut.Value.ToUniversalTime()),
                    MainClientId = booking.ClientId,
                    BasePrice = (double)basePricePerNight,
                    RoomCost = (double)roomCost // Добавляем расчетную стоимость
                };

                var response = await _accomClient.CreateAccommodationAsync(request);

                if (response.Accommodation != null)
                {
                    MessageBox.Show($"Проживание успешно создано!\nСтоимость: {roomCost} руб. за {nights} ночей");
                    AccomAdded?.Invoke();
                    Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }

        private void btnCancel_Click_1(object sender, EventArgs e)
        {
            Close();
        }
    }
}