using HotelServer.Booking;
using Grpc.Core;
using HotelServer.Cmn;


namespace HotelClient
{
    public partial class BookingForm : Form
    {
        private readonly BookingService.BookingServiceClient _bookingClient;

        private readonly ChannelBase _channel;
        public int SelectedBookingId { get; private set; } = -1;
        public bool IsSelectionMode { get; set; } = false;
        public BookingForm(ChannelBase channel, bool isSelectionMode = false)
        {
            InitializeComponent();
            _channel = channel;
            _bookingClient = new BookingService.BookingServiceClient(_channel);
            IsSelectionMode = isSelectionMode;

            ConfigureForm();
            ConfigureDataGridView();
            LoadBookings();
        }

        private void ConfigureForm()
        {
            if (IsSelectionMode)
            {
                Text = "Выберите бронирование";
                btnAdd.Visible = false;
                btnEdit.Visible = false;
                btnCancel.Visible = false;
                btnAccom.Visible = false;
                btnBack.Text = "Отмена";

                dataGridView1.CellDoubleClick += (s, e) => SelectBookingAndClose();
            }
        }

        private void SelectBookingAndClose()
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                SelectedBookingId = (int)dataGridView1.SelectedRows[0].Cells["Id"].Value;
                DialogResult = DialogResult.OK;
                Close();
            }
        }

        private void ConfigureDataGridView()
        {
            dataGridView1.Columns.Clear();

            dataGridView1.Columns.Add("Id", "ID");
            dataGridView1.Columns.Add("CustomerName", "Клиент");
            dataGridView1.Columns.Add("RoomType", "Тип номера");
            dataGridView1.Columns.Add("RoomNumber", "Номер комнаты");
            dataGridView1.Columns.Add("CheckInDate", "Дата заезда");
            dataGridView1.Columns.Add("CheckOutDate", "Дата выезда");
            dataGridView1.Columns.Add("Status", "Статус");
            dataGridView1.Columns.Add("Guests", "Кол-во гостей");

            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
            dataGridView1.Columns["Guests"].Width = 55;
            dataGridView1.Columns["CustomerName"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dataGridView1.Columns["RoomType"].Width = 120;
            dataGridView1.Columns["RoomNumber"].Width = 70;
            dataGridView1.Columns["CheckInDate"].Width = 120;
            dataGridView1.Columns["CheckOutDate"].Width = 120;
            dataGridView1.Columns["Status"].Width = 100;
            dataGridView1.ReadOnly = true;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.Columns["Id"].Visible = false;
        }

        private async void LoadBookings()
        {
            try
            {
                var response = await _bookingClient.GetAllBookingsAsync(new Empty());
                dataGridView1.Rows.Clear();

                foreach (var booking in response.Bookings)
                {
                    dataGridView1.Rows.Add(
                        booking.Id,
                        booking.ClientName,
                        booking.RoomType,
                        booking.RoomNumber,
                        booking.CheckInDate,
                        booking.CheckOutDate,
                        booking.Status,
                        booking.NumOfGuests
                    );
                }
            }
            catch (RpcException ex)
            {
                MessageBox.Show($"Ошибка загрузки бронирований: {ex.Status.Detail}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            DialogResult = IsSelectionMode ? DialogResult.Cancel : DialogResult.OK;
            Close();
        }

        private async void btnAdd_Click(object sender, EventArgs e)
        {
            if (IsSelectionMode) return;

            var addForm = new AddBookingForm(_channel);
            addForm.BookingAdded += LoadBookings;
            addForm.ShowDialog();
        }

        private async void btnEdit_Click(object sender, EventArgs e)
        {
            if (IsSelectionMode || dataGridView1.SelectedRows.Count == 0)
                return;

            var selectedRow = dataGridView1.SelectedRows[0];
            var bookingId = (int)selectedRow.Cells["Id"].Value;
            var currentStatus = selectedRow.Cells["Status"].Value.ToString();

            if (currentStatus != "Активно")
            {
                MessageBox.Show("Редактировать можно только активные бронирования",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                var response = await _bookingClient.GetBookingAsync(
                    new GetBookingRequest { Id = bookingId });

                if (response.Success)
                {
                    var editForm = new EditBookingForm(_channel, response.Booking);
                    editForm.BookingUpdated += LoadBookings;
                    editForm.ShowDialog();
                }
                else
                {
                    MessageBox.Show(response.Message, "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (RpcException ex)
            {
                MessageBox.Show($"Ошибка получения данных бронирования: {ex.Status.Detail}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            //_channel?.ShutdownAsync().Wait();
            base.OnFormClosed(e);
        }

        private async void btnAccom_Click(object sender, EventArgs e)
        {
            if (IsSelectionMode || dataGridView1.SelectedRows.Count == 0)
                return;

            var selectedRow = dataGridView1.SelectedRows[0];
            var bookingId = (int)selectedRow.Cells["Id"].Value;
            var customerName = selectedRow.Cells["CustomerName"].Value.ToString();
            var currentStatus = selectedRow.Cells["Status"].Value.ToString();

            if (currentStatus != "Активно")
            {
                MessageBox.Show("Можно переводить в проживание только активные бронирования",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (MessageBox.Show($"Перевести бронирование клиента {customerName} в статус проживания?",
                "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    var bookingResponse = await _bookingClient.GetBookingAsync(new GetBookingRequest { Id = bookingId });

                    if (!bookingResponse.Success)
                    {
                        MessageBox.Show(bookingResponse.Message, "Ошибка",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    var updateRequest = new UpdateBookingRequest
                    {
                        Id = bookingId,
                        ClientId = bookingResponse.Booking.ClientId,
                        RoomType = bookingResponse.Booking.RoomType,
                        CheckInDate = bookingResponse.Booking.CheckInDate,
                        CheckOutDate = bookingResponse.Booking.CheckOutDate,
                        NumOfGuests = bookingResponse.Booking.NumOfGuests,
                        Status = "Проживание"
                    };

                    var updateResponse = await _bookingClient.UpdateBookingAsync(updateRequest);

                    if (updateResponse.Success)
                    {
                        MessageBox.Show("Бронирование переведено в статус проживания", "Успех",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadBookings();
                    }
                    else
                    {
                        MessageBox.Show(updateResponse.Message, "Ошибка",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (RpcException ex)
                {
                    MessageBox.Show($"Ошибка при изменении статуса: {ex.Status.Detail}",
                        "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private async void btnCancel_Click(object sender, EventArgs e)
        {
            if (IsSelectionMode || dataGridView1.SelectedRows.Count == 0)
                return;

            var selectedRow = dataGridView1.SelectedRows[0];
            var bookingId = (int)selectedRow.Cells["Id"].Value;
            var customerName = selectedRow.Cells["CustomerName"].Value.ToString();
            var currentStatus = selectedRow.Cells["Status"].Value.ToString();

            if (currentStatus != "Активно")
            {
                MessageBox.Show("Можно отменять только активные бронирования",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (MessageBox.Show($"Отменить бронирование клиента {customerName}?",
                "Подтверждение отмены", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    var bookingResponse = await _bookingClient.GetBookingAsync(new GetBookingRequest { Id = bookingId });

                    if (!bookingResponse.Success)
                    {
                        MessageBox.Show(bookingResponse.Message, "Ошибка",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    var updateRequest = new UpdateBookingRequest
                    {
                        Id = bookingId,
                        ClientId = bookingResponse.Booking.ClientId,
                        RoomType = bookingResponse.Booking.RoomType,
                        CheckInDate = bookingResponse.Booking.CheckInDate,
                        CheckOutDate = bookingResponse.Booking.CheckOutDate,
                        NumOfGuests = bookingResponse.Booking.NumOfGuests,
                        Status = "Отменено"
                    };

                    var updateResponse = await _bookingClient.UpdateBookingAsync(updateRequest);

                    if (updateResponse.Success)
                    {
                        MessageBox.Show("Бронирование успешно отменено", "Успех",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadBookings();
                    }
                    else
                    {
                        MessageBox.Show(updateResponse.Message, "Ошибка",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (RpcException ex)
                {
                    MessageBox.Show($"Ошибка при отмене бронирования: {ex.Status.Detail}",
                        "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}