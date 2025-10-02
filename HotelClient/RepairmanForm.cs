using HotelServer.Repair;
using HotelServer.Cmn;
using Grpc.Core;
using System.Data;
using System.Windows.Forms;

namespace HotelClient
{
    public partial class RepairmanForm : Form
    {
        private readonly RepairService.RepairServiceClient _client;
        private readonly ChannelBase _channel;
        private System.Windows.Forms.Timer _refreshTimer;

        public RepairmanForm(ChannelBase channel)
        {
            InitializeComponent();
            _channel = channel;
            _client = new RepairService.RepairServiceClient(_channel);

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
            drvRequests.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            drvRequests.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

            // Скрытый столбец Id
            drvRequests.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Id",
                HeaderText = "ID",
                Width = 50,
                Visible = false
            });

            // Столбец "Номер комнаты"
            drvRequests.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "RoomNumber",
                HeaderText = "Номер комнаты",
                Width = 80,
                Resizable = DataGridViewTriState.False
            });

            // Столбец "Описание проблемы"
            var descriptionColumn = new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Description",
                HeaderText = "Описание проблемы",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    WrapMode = DataGridViewTriState.True
                }
            };
            drvRequests.Columns.Add(descriptionColumn);

            // Столбец "Статус"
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
            drvRequests.RowTemplate.Height = 40;
        }

        private async void LoadRequests()
        {
            try
            {
                var response = await _client.GetRepairRequestsAsync(new Empty());

                var table = new DataTable();
                table.Columns.Add("Id", typeof(int));
                table.Columns.Add("RoomNumber", typeof(string));
                table.Columns.Add("Description", typeof(string));
                table.Columns.Add("Status", typeof(string));
                table.Columns.Add("Completed", typeof(bool));

                foreach (var request in response.Requests)
                {
                    table.Rows.Add(
                        request.Id,
                        request.RoomNumber,
                        request.Description,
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
            base.OnFormClosing(e);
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
                var selectedRow = drvRequests.SelectedRows[0];

                if (selectedRow.DataBoundItem is DataRowView rowView)
                {
                    var selectedId = (int)rowView["Id"];

                    var response = await _client.CompleteRequestAsync(
                        new RepairRequestId { Id = selectedId });

                    if (response.Success)
                    {
                        MessageBox.Show("Заявка на ремонт успешно завершена",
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

        private void btnRefresh_Click_1(object sender, EventArgs e)
        {
            LoadRequests();
        }
    }
}