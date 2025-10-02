using Grpc.Core;
using Google.Protobuf.WellKnownTypes;
using HotelServer.Accom;
using HotelServer.Client;
using HotelServer.RoomControl;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using HotelServer.Accommodation;
using HotelServer.Cmn;
using Empty = HotelServer.Cmn.Empty;

namespace HotelClient
{
    public partial class AddAccomWithoutBookingForm : Form
    {
        public event Action? AccomAdded;
        private readonly AccommodationService.AccommodationServiceClient _accomClient;
        private readonly ClientService.ClientServiceClient _clientService;
        private readonly RoomService.RoomServiceClient _roomService;

        private List<int> _selectedClientIds = new();
        private List<(DateTime, DateTime)> _bookedRanges = new();
        // private string _selectedRoomNumber = null; // Удаляем неиспользуемую переменную

        public AddAccomWithoutBookingForm(ChannelBase channel)
        {
            InitializeComponent();
            _accomClient = new AccommodationService.AccommodationServiceClient(channel);
            _clientService = new ClientService.ClientServiceClient(ChannelManager.GetChannel("Client"));
            _roomService = new RoomService.RoomServiceClient(ChannelManager.GetChannel("RoomControl"));
            SetupForm();
        }

        private void SetupForm()
        {
            numGuest.Minimum = 1;
            numGuest.Maximum = 7;
            numGuest.Value = 1;

            cmbRoomType.Items.AddRange(new[]
            {
                "Стандарт (макс. 3 гостя)",
                "Люкс (макс. 4 гостя)",
                "Семейный (макс. 7 гостей)",
                "Делюкс (макс. 4 гостя)"
            });
            cmbRoomType.SelectedIndex = 0;

            customCalendarIn.Visible = false;
            customCalendarOut.Visible = false;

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
            txtDateIn.TextChanged += async (s, e) => 
            {
                await UpdateAvailableRoomsAsync();
                // Обновляем календарь выезда с учетом выбранной даты заезда
                if (DateTime.TryParse(txtDateIn.Text, out var checkIn))
                {
                    var bookedDates = _bookedRanges
                        .SelectMany(range => Enumerable.Range(0, (range.Item2 - range.Item1).Days + 1)
                            .Select(offset => range.Item1.AddDays(offset)))
                        .Where(date => date > checkIn)
                        .ToList();
                    customCalendarOut.SetBookedDates(bookedDates);
                }
            };
            txtDateOut.TextChanged += async (s, e) => await UpdateAvailableRoomsAsync();
        }

        private async Task LoadBookedDatesForRoom(string roomNumber)
        {
            try
            {
                var response = await _accomClient.GetAllAccommodationsAsync(new Empty());
                if (!int.TryParse(roomNumber, out int roomNumberInt))
                {
                    _bookedRanges = new List<(DateTime, DateTime)>();
                    return;
                }
                _bookedRanges = response.Accommodations
                    .Where(a => a.RoomNumber.ToString() == roomNumber && a.Status != "Отменено")
                    .Select(a => (
                        a.CheckInDate.ToDateTime(),
                        a.PlannedCheckOutDate.ToDateTime().AddDays(-1)
                    ))
                    .ToList();
            }
            catch (Exception ex)
            {
                _bookedRanges = new List<(DateTime, DateTime)>();
            }
        }

        private async Task LoadBookedDates()
        {
            try
            {
                // Получаем все номера выбранного типа
                string selectedRoomType = cmbRoomType.SelectedItem?.ToString().Split(' ')[0];
                if (string.IsNullOrEmpty(selectedRoomType)) return;

                var roomsResponse = await _roomService.GetAllRoomsAsync(new Empty());
                var roomsOfType = roomsResponse.Rooms.Where(r => r.Type == selectedRoomType).ToList();

                if (!roomsOfType.Any()) return;

                // Получаем все проживания
                var accomResponse = await _accomClient.GetAllAccommodationsAsync(new Empty());
                var activeAccommodations = accomResponse.Accommodations
                    .Where(a => a.Status != "Отменено")
                    .ToList();

                // Для каждой даты проверяем, заняты ли все номера данного типа
                var allBookedRanges = activeAccommodations
                    .Where(a => roomsOfType.Any(r => r.RoomNumber == a.RoomNumber.ToString()))
                    .Select(a => (
                        a.CheckInDate.ToDateTime(),
                        a.PlannedCheckOutDate.ToDateTime().AddDays(-1)
                    ))
                    .ToList();

                // Группируем по датам и проверяем, заняты ли все номера
                var dateOccupancy = new Dictionary<DateTime, int>();
                
                foreach (var range in allBookedRanges)
                {
                    for (var date = range.Item1; date <= range.Item2; date = date.AddDays(1))
                    {
                        if (!dateOccupancy.ContainsKey(date))
                            dateOccupancy[date] = 0;
                        dateOccupancy[date]++;
                    }
                }

                // Блокируем даты только если все номера данного типа заняты
                _bookedRanges = dateOccupancy
                    .Where(kvp => kvp.Value >= roomsOfType.Count())
                    .Select(kvp => (kvp.Key, kvp.Key))
                    .ToList();

                // Конвертируем в диапазоны для оптимизации
                _bookedRanges = ConvertDatesToRanges(_bookedRanges.Select(r => r.Item1).ToList());
            }
            catch (Exception ex)
            {
                _bookedRanges = new List<(DateTime, DateTime)>();
            }
        }

        private List<(DateTime, DateTime)> ConvertDatesToRanges(List<DateTime> dates)
        {
            if (!dates.Any()) return new List<(DateTime, DateTime)>();

            var sortedDates = dates.OrderBy(d => d).ToList();
            var ranges = new List<(DateTime, DateTime)>();
            var start = sortedDates[0];
            var end = start;

            for (int i = 1; i < sortedDates.Count; i++)
            {
                if (sortedDates[i] == end.AddDays(1))
                {
                    end = sortedDates[i];
                }
                else
                {
                    ranges.Add((start, end));
                    start = sortedDates[i];
                    end = start;
                }
            }
            ranges.Add((start, end));

            return ranges;
        }

        private async Task UpdateAvailableRoomsAsync()
        {
            if (!DateTime.TryParse(txtDateIn.Text, out var checkIn) ||
                !DateTime.TryParse(txtDateOut.Text, out var checkOut))
            {
                Console.WriteLine("Invalid date format");
                return;
            }

            // Используем короткое название типа
            string selectedRoomType = cmbRoomType.SelectedItem?.ToString().Split(' ')[0];
            if (string.IsNullOrEmpty(selectedRoomType))
            {
                Console.WriteLine("Room type not selected");
                return;
            }

            Console.WriteLine($"Requesting rooms: Type='{selectedRoomType}', CheckIn={checkIn:yyyy-MM-dd}, CheckOut={checkOut:yyyy-MM-dd}");

            try
            {
                var request = new RoomFilter
                {
                    Type = selectedRoomType,
                    CheckIn = checkIn.ToString("yyyy-MM-dd"),
                    CheckOut = checkOut.ToString("yyyy-MM-dd")
                };

                var response = await _roomService.GetAvailableRoomsAsync(request);
                Console.WriteLine($"Received {response.Rooms.Count} rooms");

                listBoxAvailableRooms.Items.Clear();

                if (response.Rooms.Count == 0)
                {
                    listBoxAvailableRooms.Items.Add("Нет свободных номеров на выбранные даты");
                    listBoxAvailableRooms.Enabled = false;
                }
                else
                {
                    foreach (var room in response.Rooms)
                    {
                        listBoxAvailableRooms.Items.Add($"{room.RoomNumber} - {room.Type}");
                    }
                    listBoxAvailableRooms.Enabled = true;
                }
            }
            catch (RpcException ex)
            {
                Console.WriteLine($"gRPC error: {ex.Status.Detail}");
                MessageBox.Show($"Ошибка при загрузке номеров: {ex.Status.Detail}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private decimal CalculateBasePrice(string roomType, DateTime checkIn, DateTime checkOut)
        {
            var days = (checkOut - checkIn).Days;
            return roomType switch
            {
                "Стандарт" => 1000m * days,
                "Люкс" => 2000m * days,
                "Семейный" => 2500m * days,
                "Делюкс" => 3000m * days,
                _ => 1500m * days
            };
        }

        private async void btnSave_Click_1(object sender, EventArgs e)
        {
            if (!ValidateInputs()) return;

            try
            {
                // 1. Создаем основное проживание
                var selectedRoomInfo = listBoxAvailableRooms.SelectedItem.ToString();
                var roomNumber = selectedRoomInfo.Split(' ')[0];
                var roomResponse = await _roomService.GetAllRoomsAsync(new Empty());
                if (!int.TryParse(roomNumber, out int roomNumberInt))
                {
                    MessageBox.Show("Ошибка определения номера комнаты", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                var room = roomResponse.Rooms.FirstOrDefault(r => r.RoomNumber == roomNumber);

                if (room == null)
                {
                    MessageBox.Show("Выбранный номер не найден", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                var createRequest = new CreateAccommodationRequest
                {
                    RoomId = room.Id,
                    CheckInDate = Timestamp.FromDateTime(DateTime.SpecifyKind(DateTime.Parse(txtDateIn.Text), DateTimeKind.Utc)),
                    PlannedCheckOutDate = Timestamp.FromDateTime(DateTime.SpecifyKind(DateTime.Parse(txtDateOut.Text), DateTimeKind.Utc)),
                    BasePrice = (double)CalculateBasePrice(room.Type,
                        DateTime.Parse(txtDateIn.Text),
                        DateTime.Parse(txtDateOut.Text))
                };

                // Устанавливаем клиента как основного
                if (_selectedClientIds.Count > 0)
                    createRequest.MainClientId = _selectedClientIds[0];

                var accomResponse = await _accomClient.CreateAccommodationAsync(createRequest);

                MessageBox.Show("Проживание успешно создано!", "Успех",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                AccomAdded?.Invoke();
                Close();
            }
            catch (RpcException ex)
            {
                MessageBox.Show($"Ошибка при создании проживания: {ex.Status.Detail}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAddGuest_Click_1(object sender, EventArgs e)
        {
            var clientsForm = new ClientsViewForm(ChannelManager.GetChannel("Client"))
            {
                IsSelectionMode = true
            };

            if (clientsForm.ShowDialog() == DialogResult.OK)
            {
                // Добавляем нового клиента в список, а не заменяем весь список
                _selectedClientIds.Add(clientsForm.SelectedClientId);

                // Добавляем имя клиента в список без очистки предыдущих записей
                txtGuestsList.Items.Add(clientsForm.SelectedClientName);
            }
            if (!_selectedClientIds.Contains(clientsForm.SelectedClientId))
            {
                _selectedClientIds.Add(clientsForm.SelectedClientId);
                txtGuestsList.Items.Add(clientsForm.SelectedClientName);
            }
            else
            {
                MessageBox.Show("Этот клиент уже добавлен");
            }
        }

        private void customCalendarIn_DateSelected(DateTime date)
        {
            txtDateIn.Text = date.ToString("yyyy-MM-dd");
            customCalendarIn.Visible = false;
            
            // Обновляем календарь выезда с учетом выбранной даты заезда
            var bookedDates = _bookedRanges
                .SelectMany(range => Enumerable.Range(0, (range.Item2 - range.Item1).Days + 1)
                    .Select(offset => range.Item1.AddDays(offset)))
                .Where(d => d > date)
                .ToList();
            customCalendarOut.SetBookedDates(bookedDates);
        }

        private void customCalendarOut_DateSelected(DateTime date)
        {
            txtDateOut.Text = date.ToString("yyyy-MM-dd");
            customCalendarOut.Visible = false;
        }

        private void btnCancel_Click_1(object sender, EventArgs e)
        {
            Close();
        }

        private bool ValidateInputs()
        {
            if (!DateTime.TryParse(txtDateIn.Text, out var checkIn) ||
                !DateTime.TryParse(txtDateOut.Text, out var checkOut))
            {
                MessageBox.Show("Укажите корректные даты проживания",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (checkOut <= checkIn)
            {
                MessageBox.Show("Дата выезда должна быть позже даты заезда",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (listBoxAvailableRooms.SelectedItem == null)
            {
                MessageBox.Show("Выберите номер из списка доступных",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (_selectedClientIds.Count == 0)
            {
                MessageBox.Show("Добавьте хотя бы одного гостя",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void btnDateIn_Click_1(object sender, EventArgs e)
        {
            customCalendarOut.Visible = false;
            customCalendarIn.Visible = true;
        }

        private void btnDateOut_Click_1(object sender, EventArgs e)
        {
            customCalendarIn.Visible = false;
            customCalendarOut.Visible = true;
        }

        private async void AddAccomWithoutBookingForm_Load_1(object sender, EventArgs e)
        {
            customCalendarIn.DateSelected += customCalendarIn_DateSelected;
            customCalendarOut.DateSelected += customCalendarOut_DateSelected;
            listBoxAvailableRooms.SelectedIndexChanged += listBoxAvailableRooms_SelectedIndexChanged;
            
            // Загружаем занятые даты для выбранного типа номера
            await LoadBookedDates();
            
            // Обновляем календари с занятыми датами
            var bookedDates = _bookedRanges
                .SelectMany(range => Enumerable.Range(0, (range.Item2 - range.Item1).Days + 1)
                    .Select(offset => range.Item1.AddDays(offset)))
                .ToList();
            customCalendarIn.SetBookedDates(bookedDates);
            customCalendarOut.SetBookedDates(bookedDates);
        }

        private async void listBoxAvailableRooms_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBoxAvailableRooms.SelectedItem == null) return;
            var selectedRoomInfo = listBoxAvailableRooms.SelectedItem.ToString();
            // Предполагаем, что номер комнаты — это первое число в строке (например, "101 - ...")
            var roomNumberStr = selectedRoomInfo.Split(' ')[0];
            await LoadBookedDatesForRoom(roomNumberStr);
            // Обновляем календарь только для выбранного номера
            var bookedDates = _bookedRanges
                .SelectMany(range => Enumerable.Range(0, (range.Item2 - range.Item1).Days + 1)
                    .Select(offset => range.Item1.AddDays(offset)))
                .ToList();
            customCalendarIn.SetBookedDates(bookedDates);
            customCalendarOut.SetBookedDates(bookedDates);
        }

        private void txtGuestsList_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            if (txtGuestsList.SelectedIndex >= 0)
            {
                _selectedClientIds.RemoveAt(txtGuestsList.SelectedIndex);
                txtGuestsList.Items.RemoveAt(txtGuestsList.SelectedIndex);
            }
        }
    }
}