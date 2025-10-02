using Grpc.Core;
using HotelServer.Accommodation;
using HotelServer.RoomControl;

namespace HotelClient
{
    public partial class AccomForm : Form
    {
        private readonly AccommodationService.AccommodationServiceClient _accommodationClient;
        private readonly ChannelBase _channel;
        private readonly RoomService.RoomServiceClient _roomService;

        public AccomForm()
        {
            InitializeComponent();

            _channel = ChannelManager.GetChannel("Accom");
            _accommodationClient = new AccommodationService.AccommodationServiceClient(_channel);
            _roomService = new RoomService.RoomServiceClient(ChannelManager.GetChannel("RoomControl"));

            ConfigureDataGridView();
            LoadAccommodations();
        }

        private void ConfigureDataGridView()
        {
            dataGridView1.Columns.Clear();

            dataGridView1.Columns.Add("Id", "ID");
            dataGridView1.Columns.Add("BookingId", "ID бронирования");
            dataGridView1.Columns.Add("RoomNumber", "Номер комнаты");
            dataGridView1.Columns.Add("CheckInDate", "Дата заезда");
            dataGridView1.Columns.Add("PlannedCheckOutDate", "Дата выезда");
            dataGridView1.Columns.Add("Status", "Статус");
            dataGridView1.Columns.Add("BasePrice", "Базовая цена");
            dataGridView1.Columns.Add("RoomCost", "Стоимость проживания");
            dataGridView1.Columns.Add("TotalCost", "Общая стоимость");
            dataGridView1.Columns.Add("PaidAmount", "Оплачено");

            // Обновим порядок колонок (пример)
            dataGridView1.Columns["RoomCost"].DisplayIndex = 6; // После BasePrice
            dataGridView1.Columns["TotalCost"].HeaderText = "Общая стоимость (проживание + услуги)";

            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.ReadOnly = true;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            // скрываем ID, если нужно
            dataGridView1.Columns["Id"].Visible = false;
        }

        private async void LoadAccommodations()
        {
            try
            {
                // Получаем список всех проживаний
                var accommodations = await _accommodationClient.GetAllAccommodationsAsync(new HotelServer.Cmn.Empty());

                // Получаем список всех комнат один раз
                var allRooms = await _roomService.GetAllRoomsAsync(new HotelServer.Cmn.Empty());

                // Создаем словарь для быстрого поиска комнаты по ID
                var roomsDict = allRooms.Rooms.ToDictionary(r => r.Id, r => r.RoomNumber);

                dataGridView1.Rows.Clear();

                foreach (var accom in accommodations.Accommodations)
                {
                    // Получаем номер комнаты из словаря
                    string roomNumber = roomsDict.TryGetValue(accom.RoomNumber, out var number)
                        ? number
                        : $"ID: {accom.RoomNumber}"; // Fallback, если комната не найдена

                    // Рассчитываем стоимость проживания
                    var nights = (accom.PlannedCheckOutDate?.ToDateTime() - accom.CheckInDate.ToDateTime())?.Days ?? 0;
                    var roomCost = accom.BasePrice * nights;

                    dataGridView1.Rows.Add(
                        accom.Id,
                        accom.BookingId,
                        roomNumber, // Отображаем номер комнаты
                        accom.CheckInDate.ToDateTime().ToShortDateString(),
                        accom.PlannedCheckOutDate?.ToDateTime().ToShortDateString(),
                        accom.Status,
                        accom.BasePrice.ToString("C"),
                        accom.RoomCost.ToString("C"),
                        accom.TotalCost.ToString("C"),
                        accom.PaidAmount.ToString("C")
                    );
                }
            }
            catch (RpcException ex)
            {
                MessageBox.Show($"Ошибка загрузки проживаний: {ex.Status.Detail}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Close();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            // _channel?.ShutdownAsync().Wait(); // если нужно
            base.OnFormClosed(e);
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            // Получаем канал для BookingService (порт 5006)
            var bookingChannel = ChannelManager.GetChannel("Booking");

            using var chooseForm = new ChooseAccomForm(bookingChannel);
            if (chooseForm.ShowDialog() == DialogResult.OK)
            {
                switch (chooseForm.SelectedChoice)
                {
                    case ChooseAccomForm.AccommodationChoice.WithBooking:
                        var addForm = new AddAccomForm(
                            _channel, // Канал для AccommodationService
                            chooseForm.SelectedBookingId);
                        addForm.AccomAdded += LoadAccommodations;
                        addForm.ShowDialog();
                        break;

                    case ChooseAccomForm.AccommodationChoice.WithoutBooking:
                        var addWithoutForm = new AddAccomWithoutBookingForm(_channel);
                        addWithoutForm.AccomAdded += LoadAccommodations;
                        addWithoutForm.ShowDialog();
                        break;
                }
            }
        }
        private async void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите проживание для удаления", "Внимание",
                               MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var selectedRow = dataGridView1.SelectedRows[0];
            var accomId = (int)selectedRow.Cells["Id"].Value;
            var roomNumber = selectedRow.Cells["RoomNumber"].Value.ToString();
            var checkInDate = selectedRow.Cells["CheckInDate"].Value.ToString();

            var confirmResult = MessageBox.Show(
                $"Вы уверены, что хотите удалить проживание в комнате {roomNumber} от {checkInDate}?",
                "Подтверждение удаления",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirmResult != DialogResult.Yes)
            {
                return;
            }

            try
            {
                var deleteRequest = new DeleteAccommodationRequest { AccommodationId = accomId };
                var response = await _accommodationClient.DeleteAccommodationAsync(deleteRequest);

                if (response.Success)
                {
                    MessageBox.Show("Проживание успешно удалено", "Успех",
                                  MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadAccommodations(); // Обновляем список
                }
                else
                {
                    MessageBox.Show(response.Message, "Ошибка",
                                  MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (RpcException ex)
            {
                MessageBox.Show($"Ошибка при удалении проживания: {ex.Status.Detail}",
                              "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnBack_Click_1(object sender, EventArgs e)
        {
            Close();
        }
    }
}