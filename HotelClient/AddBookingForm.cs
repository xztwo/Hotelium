using Grpc.Core;
using HotelServer.Booking;
using HotelServer.RoomControl;
using HotelServer.Cmn;

namespace HotelClient
{
    public partial class AddBookingForm : Form
    {
        public event Action? BookingAdded;
        private readonly BookingService.BookingServiceClient _bookingClient;
        private int _selectedClientId;
        private readonly RoomService.RoomServiceClient _roomClient;

        private List<(DateTime, DateTime)> _bookedRanges = new();
        private string _selectedRoomNumber = null;

        private bool _selectingCheckIn = false;
        private bool _selectingCheckOut = false;

        public AddBookingForm(ChannelBase channel)
        {
            InitializeComponent();
            _bookingClient = new BookingService.BookingServiceClient(channel);
            var roomChannel = ChannelManager.GetChannel("RoomControl");
            _roomClient = new RoomService.RoomServiceClient(roomChannel);
            SetupForm();
        }

        private async void SetupForm()
        {
            numGuest.Minimum = 1;
            numGuest.Maximum = 7;
            numGuest.Value = 1;

            // Используем короткие названия в комбобоксе
            cmbRoomType.Items.AddRange(new[]
            {
                "Стандарт",
                "Люкс",
                "Семейный",
                "Делюкс"
            });
            cmbRoomType.SelectedIndex = 0;

            // Скрываем кастомные календари изначально
            customCalendarIn.Visible = false;
            customCalendarOut.Visible = false;

            await LoadBookedDates();

            // Передаём занятые даты в календари
            var bookedDates = _bookedRanges
                .SelectMany(range => Enumerable.Range(0, (range.Item2 - range.Item1).Days + 1)
                    .Select(offset => range.Item1.AddDays(offset)))
                .ToList();

            customCalendarIn.SetBookedDates(bookedDates);
            customCalendarOut.SetBookedDates(bookedDates);

            // Подписываемся на выбор даты в календарях
            customCalendarIn.DateSelected += customCalendarIn_DateSelected_1;
            customCalendarOut.DateSelected += customCalendarOut_DateSelected_1;

            cmbRoomType.SelectedIndexChanged += async (s, e) => 
            {
                await LoadBookedDates();
                await UpdateAvailableRoomsAsync();
                
                // Обновляем календари с новыми занятыми датами
                var bookedDates = _bookedRanges
                    .SelectMany(range => Enumerable.Range(0, (range.Item2 - range.Item1).Days + 1)
                        .Select(offset => range.Item1.AddDays(offset)))
                    .ToList();
                customCalendarIn.SetBookedDates(bookedDates);
                customCalendarOut.SetBookedDates(bookedDates);
            };
            txtDateIn.TextChanged += async (s, e) => await UpdateAvailableRoomsAsync();
            txtDateOut.TextChanged += async (s, e) => await UpdateAvailableRoomsAsync();
        }

        private async Task LoadBookedDates()
        {
            try
            {
                string selectedRoomType = cmbRoomType.SelectedItem?.ToString();
                if (string.IsNullOrEmpty(selectedRoomType)) return;

                // Получаем все номера выбранного типа
                var allRoomsResponse = await _roomClient.GetAllRoomsAsync(new Empty());
                var roomsOfType = allRoomsResponse.Rooms.Where(r => r.Type == selectedRoomType).ToList();
                
                if (!roomsOfType.Any()) return;

                // Получаем все бронирования
                var bookingsResponse = await _bookingClient.GetAllBookingsAsync(new Empty());
                var activeBookings = bookingsResponse.Bookings
                    .Where(b => b.Status != "Отменено")
                    .ToList();

                // Создаем словарь для отслеживания занятости каждого номера по датам
                var roomOccupancy = new Dictionary<int, List<(DateTime, DateTime)>>();
                
                // Инициализируем пустые списки для всех номеров
                foreach (var room in roomsOfType)
                {
                    roomOccupancy[room.Id] = new List<(DateTime, DateTime)>();
                }

                // Заполняем занятость номеров
                foreach (var booking in activeBookings)
                {
                    if (roomOccupancy.ContainsKey(booking.RoomId))
                    {
                        roomOccupancy[booking.RoomId].Add((
                            DateTime.Parse(booking.CheckInDate),
                            DateTime.Parse(booking.CheckOutDate).AddDays(-1)
                        ));
                    }
                }

                // Находим даты, когда ВСЕ номера данного типа заняты
                var allDates = new HashSet<DateTime>();
                var startDate = DateTime.Today;
                var endDate = DateTime.Today.AddMonths(6); // Проверяем на 6 месяцев вперед

                for (var date = startDate; date <= endDate; date = date.AddDays(1))
                {
                    var occupiedRoomsCount = 0;
                    
                    foreach (var room in roomsOfType)
                    {
                        var isOccupied = roomOccupancy[room.Id].Any(range => 
                            date >= range.Item1 && date <= range.Item2);
                        
                        if (isOccupied)
                            occupiedRoomsCount++;
                    }

                    // Если все номера данного типа заняты на эту дату, добавляем её в заблокированные
                    if (occupiedRoomsCount == roomsOfType.Count)
                    {
                        allDates.Add(date);
                    }
                }

                // Преобразуем отдельные даты в диапазоны для оптимизации
                _bookedRanges = ConvertDatesToRanges(allDates);
            }
            catch (RpcException ex)
            {
                MessageBox.Show($"Ошибка при загрузке дат: {ex.Status.Detail}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private List<(DateTime, DateTime)> ConvertDatesToRanges(HashSet<DateTime> dates)
        {
            if (!dates.Any()) return new List<(DateTime, DateTime)>();

            var sortedDates = dates.OrderBy(d => d).ToList();
            var ranges = new List<(DateTime, DateTime)>();
            
            var rangeStart = sortedDates[0];
            var rangeEnd = sortedDates[0];

            for (int i = 1; i < sortedDates.Count; i++)
            {
                if (sortedDates[i] == rangeEnd.AddDays(1))
                {
                    // Продолжаем текущий диапазон
                    rangeEnd = sortedDates[i];
                }
                else
                {
                    // Завершаем текущий диапазон и начинаем новый
                    ranges.Add((rangeStart, rangeEnd));
                    rangeStart = sortedDates[i];
                    rangeEnd = sortedDates[i];
                }
            }

            // Добавляем последний диапазон
            ranges.Add((rangeStart, rangeEnd));

            return ranges;
        }

        private async Task LoadBookedDatesForRoom(string roomNumber)
        {
            try
            {
                if (!int.TryParse(roomNumber, out int roomId))
                {
                    _bookedRanges = new List<(DateTime, DateTime)>();
                    return;
                }

                var response = await _bookingClient.GetAllBookingsAsync(new Empty());
                _bookedRanges = response.Bookings
                    .Where(b => b.RoomId == roomId && b.Status != "Отменено")
                    .Select(b => (
                        DateTime.Parse(b.CheckInDate),
                        DateTime.Parse(b.CheckOutDate).AddDays(-1)
                    ))
                    .ToList();

                // Обновляем календарь только для выбранного номера
                var bookedDates = _bookedRanges
                    .SelectMany(range => Enumerable.Range(0, (range.Item2 - range.Item1).Days + 1)
                        .Select(offset => range.Item1.AddDays(offset)))
                    .ToList();
                customCalendarIn.SetBookedDates(bookedDates);
                customCalendarOut.SetBookedDates(bookedDates);
            }
            catch (RpcException ex)
            {
                MessageBox.Show($"Ошибка при загрузке дат: {ex.Status.Detail}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool IsDateAvailable(DateTime date)
        {
            return !_bookedRanges.Any(range => date >= range.Item1 && date <= range.Item2);
        }

        private void btnDateIn_Click(object sender, EventArgs e)
        {
            _selectingCheckIn = true;
            _selectingCheckOut = false;

            customCalendarOut.Visible = false;
            customCalendarIn.Visible = true;
        }

        private void btnDateOut_Click(object sender, EventArgs e)
        {
            _selectingCheckOut = true;
            _selectingCheckIn = false;

            customCalendarIn.Visible = false;
            customCalendarOut.Visible = true;
        }

        private bool ValidateInputs()
        {
            if (string.IsNullOrEmpty(txtCustomerName.Text))
            {
                MessageBox.Show("Выберите клиента", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!DateTime.TryParse(txtDateIn.Text, out var checkInDate) ||
                !DateTime.TryParse(txtDateOut.Text, out var checkOutDate))
            {
                MessageBox.Show("Выберите корректные даты", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (checkOutDate <= checkInDate)
            {
                MessageBox.Show("Дата выезда должна быть позже даты заезда", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            string selectedRoomType = cmbRoomType.SelectedItem.ToString();
            int maxGuests = selectedRoomType switch
            {
                string s when s.Contains("Стандарт") => 3,
                string s when s.Contains("Люкс") => 4,
                string s when s.Contains("Семейный") => 7,
                string s when s.Contains("Делюкс") => 4,
                _ => 2
            };

            if (numGuest.Value > maxGuests)
            {
                MessageBox.Show($"Для номера '{selectedRoomType}' максимальное количество гостей: {maxGuests}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private async void btnSave_Click_1(object sender, EventArgs e)
        {
            if (_selectedRoomNumber == null)
            {
                MessageBox.Show("Выберите номер из списка доступных", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!IsPeriodAvailable(DateTime.Parse(txtDateIn.Text), DateTime.Parse(txtDateOut.Text).AddDays(-1)))
            {
                MessageBox.Show("Выбранный период пересекается с уже забронированными датами для выбранного номера.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!ValidateInputs()) return;

            var request = new BookingRequest
            {
                ClientId = _selectedClientId,
                RoomType = cmbRoomType.SelectedItem.ToString(),
                RoomNumber = _selectedRoomNumber,
                CheckInDate = txtDateIn.Text,
                CheckOutDate = txtDateOut.Text,
                NumOfGuests = (int)numGuest.Value,
                Status = "Активно"
            };

            try
            {
                var response = await _bookingClient.CreateBookingAsync(request);

                if (response.Success)
                {
                    MessageBox.Show("Бронирование успешно создано", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    BookingAdded?.Invoke();
                    Close();
                }
                else
                {
                    MessageBox.Show(response.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (RpcException ex)
            {
                MessageBox.Show($"Ошибка при создании бронирования: {ex.Status.Detail}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click_1(object sender, EventArgs e)
        {
            Close();
        }

        private void btnSelectClient_Click_1(object sender, EventArgs e)
        {
            var clientsForm = new ClientsViewForm(ChannelManager.GetChannel("Client"))
            {
                IsSelectionMode = true
            };
            if (clientsForm.ShowDialog() == DialogResult.OK)
            {
                _selectedClientId = clientsForm.SelectedClientId;
                txtCustomerName.Text = clientsForm.SelectedClientName;
            }
        }

        private void customCalendarIn_DateSelected_1(DateTime selectedDate)
        {
            if (!_selectingCheckIn) return; // если сейчас не выбор даты заезда — игнорируем

            if (!IsDateAvailable(selectedDate))
            {
                MessageBox.Show("Эта дата уже занята", "Недоступно", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            txtDateIn.Text = selectedDate.ToString("yyyy-MM-dd");
            customCalendarIn.Visible = false;
            _selectingCheckIn = false;
        }

        private void customCalendarOut_DateSelected_1(DateTime selectedDate)
        {
            if (!_selectingCheckOut) return; // если сейчас не выбор даты выезда — игнорируем

            if (!IsDateAvailable(selectedDate))
            {
                MessageBox.Show("Эта дата уже занята", "Недоступно", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (DateTime.TryParse(txtDateIn.Text, out var checkInDate) && selectedDate <= checkInDate)
            {
                MessageBox.Show("Дата выезда должна быть позже даты заезда", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            txtDateOut.Text = selectedDate.ToString("yyyy-MM-dd");
            customCalendarOut.Visible = false;
            _selectingCheckOut = false;
        }

        private bool IsPeriodAvailable(DateTime startDate, DateTime endDate)
        {
            foreach (var range in _bookedRanges)
            {
                if (startDate <= range.Item2 && endDate >= range.Item1)
                {
                    return false;
                }
            }
            return true;
        }

        // 3. Метод для обновления списка свободных номеров
        private async Task UpdateAvailableRoomsAsync()
        {
            listBoxAvailableRooms.Items.Clear();
            listBoxAvailableRooms.Items.Add("Загрузка...");
            listBoxAvailableRooms.Enabled = false;

            try
            {
                if (!DateTime.TryParse(txtDateIn.Text, out var checkIn) ||
                    !DateTime.TryParse(txtDateOut.Text, out var checkOut))
                {
                    listBoxAvailableRooms.Items.Clear();
                    listBoxAvailableRooms.Items.Add("Укажите обе даты");
                    return;
                }

                if (checkOut <= checkIn)
                {
                    listBoxAvailableRooms.Items.Clear();
                    listBoxAvailableRooms.Items.Add("Дата выезда должна быть позже заезда");
                    return;
                }

                string selectedRoomType = cmbRoomType.SelectedItem?.ToString();
                if (string.IsNullOrEmpty(selectedRoomType))
                {
                    listBoxAvailableRooms.Items.Clear();
                    listBoxAvailableRooms.Items.Add("Выберите тип номера");
                    return;
                }

                var request = new RoomFilter
                {
                    Type = selectedRoomType,
                    CheckIn = checkIn.ToString("yyyy-MM-dd"),
                    CheckOut = checkOut.ToString("yyyy-MM-dd"),
                };

                var options = new CallOptions(deadline: DateTime.UtcNow.AddSeconds(10));
                var response = await _roomClient.GetAvailableRoomsAsync(request, options);

                listBoxAvailableRooms.Items.Clear();

                if (response.Rooms.Count == 0)
                {
                    listBoxAvailableRooms.Items.Add($"Нет свободных номеров типа '{selectedRoomType}'");
                    return;
                }

                foreach (var room in response.Rooms.OrderBy(r => r.RoomNumber))
                {
                    listBoxAvailableRooms.Items.Add($"{room.RoomNumber} - {room.Type} (Гостей: {room.Capacity})");
                }

                listBoxAvailableRooms.Enabled = true;
            }
            catch (RpcException ex)
            {
                listBoxAvailableRooms.Items.Clear();
                listBoxAvailableRooms.Items.Add($"Ошибка: {ex.Status.Detail}");
            }
        }

        private void AddBookingForm_Load(object sender, EventArgs e)
        {

        }

        private async void listBoxAvailableRooms_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            if (listBoxAvailableRooms.SelectedItem == null) return;
            var selectedRoomInfo = listBoxAvailableRooms.SelectedItem.ToString();
            var selectedRoomNumber = selectedRoomInfo.Split(' ')[0];
            _selectedRoomNumber = selectedRoomNumber;
            await LoadBookedDatesForRoom(selectedRoomNumber);
        }

        private async void listBoxAvailableRooms_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBoxAvailableRooms.SelectedItem == null) return;
            var selectedRoomInfo = listBoxAvailableRooms.SelectedItem.ToString();
            var roomNumber = selectedRoomInfo.Split(' ')[0];
            _selectedRoomNumber = roomNumber;
            await LoadBookedDatesForRoom(roomNumber);
            // Обновляем календарь только для выбранного номера
            var bookedDates = _bookedRanges
                .SelectMany(range => Enumerable.Range(0, (range.Item2 - range.Item1).Days + 1)
                    .Select(offset => range.Item1.AddDays(offset)))
                .ToList();
            customCalendarIn.SetBookedDates(bookedDates);
            customCalendarOut.SetBookedDates(bookedDates);
        }
    }
}
