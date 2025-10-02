using HotelServer.Cleaning;
using HotelServer.Cmn;
using Grpc.Core;  // Оставляем старый подход, как в BookingForm
using System.Data;
using System.Windows.Forms;

namespace HotelClient
{
    public partial class CleanerForm : Form
    {
        private readonly CleaningService.CleaningServiceClient _client;
        private readonly ChannelBase _channel;  // Используем ChannelBase как в BookingForm
        private System.Windows.Forms.Timer _refreshTimer;

        public CleanerForm(ChannelBase channel)  // Принимаем канал извне, как в BookingForm
        {
            InitializeComponent();
            _channel = channel;
            _client = new CleaningService.CleaningServiceClient(_channel);

            ConfigureDataGridView();
            LoadRequests();

            _refreshTimer = new System.Windows.Forms.Timer { Interval = 30000 };
            _refreshTimer.Tick += (s, e) => LoadRequests();
            _refreshTimer.Start();
        }

        private void ConfigureDataGridView()
        {
            drvRequests.AutoGenerateColumns = false;
            drvRequests.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            drvRequests.DefaultCellStyle.WrapMode = DataGridViewTriState.True; // Разрешаем перенос текста
            drvRequests.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells; // Автоподбор высоты строк

            // Скрытый столбец Id
            drvRequests.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Id",
                HeaderText = "ID",
                Width = 50,
                Visible = false
            });

            // Столбец "Номер комнаты" - фиксированная ширина 80
            drvRequests.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "RoomNumber",
                HeaderText = "Номер комнаты",
                Width = 80,
                Resizable = DataGridViewTriState.False // Запрещаем изменение ширины
            });

            // Столбец "Тип уборки" - с переносом текста и максимальной шириной
            var categoryColumn = new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Category",
                HeaderText = "Тип уборки",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill, // Занимает всё доступное пространство
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    WrapMode = DataGridViewTriState.True // Перенос слов
                }
            };
            drvRequests.Columns.Add(categoryColumn);

            // Столбец "Статус" - фиксированная ширина
            drvRequests.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Status",
                HeaderText = "Статус",
                Width = 100,
                Resizable = DataGridViewTriState.False
            });

            // Настройка внешнего вида
            drvRequests.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            drvRequests.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            drvRequests.DefaultCellStyle.Padding = new Padding(3);
            drvRequests.RowTemplate.Height = 40; // Увеличиваем высоту строк для переноса текста
        }

        private async void LoadRequests()
        {
            try
            {
                var response = await _client.GetCleaningRequestsAsync(new Empty());

                var table = new DataTable();
                table.Columns.Add("Id", typeof(int));
                table.Columns.Add("RoomNumber", typeof(string));
                table.Columns.Add("Category", typeof(string));
                table.Columns.Add("Status", typeof(string));
                table.Columns.Add("Completed", typeof(bool));

                foreach (var request in response.Requests)
                {
                    table.Rows.Add(
                        request.Id,
                        request.RoomNumber,
                        request.Category,
                        request.Completed ? "Выполнено" : "Ожидает",
                        request.Completed
                    );
                }

                drvRequests.Invoke((MethodInvoker)delegate
                {
                    drvRequests.DataSource = table;
                    drvRequests.ClearSelection();
                });
            }
            catch (RpcException ex)
            {
                MessageBox.Show($"Ошибка при загрузке заявок: {ex.Status.Detail}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            _refreshTimer?.Stop();
            // Не закрываем канал, так как он управляется извне (как в BookingForm)
            base.OnFormClosing(e);
        }

        private void btnRefresh_Click_1(object sender, EventArgs e)
        {
            LoadRequests();
        }

        private async void btnComplete_Click_1(object sender, EventArgs e)
        {
            if (drvRequests.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите заявку для завершения",
                    "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Получаем выбранную строку
                var selectedRow = drvRequests.SelectedRows[0];

                // Получаем Id через DataBoundItem (более надежный способ)
                if (selectedRow.DataBoundItem is DataRowView rowView)
                {
                    var selectedId = (int)rowView["Id"];

                    var response = await _client.CompleteRequestAsync(
                        new CleaningRequestId { Id = selectedId });

                    if (response.Success)
                    {
                        MessageBox.Show("Заявка успешно завершена",
                            "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadRequests();
                    }
                    else
                    {
                        MessageBox.Show(response.Message,
                            "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (RpcException ex)
            {
                MessageBox.Show($"Ошибка при завершении заявки: {ex.Status.Detail}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}