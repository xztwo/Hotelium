using Grpc.Core;
using HotelServer.Client;
using System;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using HotelServer.Cmn;

namespace HotelClient
{
    public partial class ClientsViewForm : Form
    {
        private readonly ClientService.ClientServiceClient _clientService;
        private readonly ChannelBase _channel;

        public bool IsSelectionMode { get; set; } = false;
        public int SelectedClientId { get; private set; }
        public string SelectedClientName { get; private set; }

        public ClientsViewForm(ChannelBase channel)
        {
            InitializeComponent();
            _channel = channel;
            _clientService = new ClientService.ClientServiceClient(channel);

            ConfigureDataGridView();
            AttachEventHandlers();
            _ = LoadClientsAsync(); // без await, чтобы не блокировать конструктор
        }

        private void AttachEventHandlers()
        {
            txtSearch.TextChanged += txtSearch_TextChanged;
        }

        private async void txtSearch_TextChanged(object sender, EventArgs e)
        {
            await FilterClients(txtSearch.Text);
        }

        private void ConfigureDataGridView()
        {
            dataGridViewClients.Columns.Clear();
            dataGridViewClients.Columns.Add("Id", "ID");
            dataGridViewClients.Columns.Add("LastName", "Фамилия");
            dataGridViewClients.Columns.Add("FirstName", "Имя");
            dataGridViewClients.Columns.Add("MiddleName", "Отчество");
            dataGridViewClients.Columns.Add("Phone", "Телефон");
            dataGridViewClients.Columns.Add("Passport", "Паспорт");
            dataGridViewClients.Columns.Add("Email", "Email");

            dataGridViewClients.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewClients.ReadOnly = true;
            dataGridViewClients.AllowUserToAddRows = false;
            dataGridViewClients.MultiSelect = false;
            dataGridViewClients.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            dataGridViewClients.Columns[0].Visible = false; // Скрыть столбец ID
        }

        private async Task LoadClientsAsync()
        {
            try
            {
                var response = await _clientService.GetAllClientsAsync(new Empty());
                UpdateDataGridView(response.Clients);
            }
            catch (RpcException ex)
            {
                MessageBox.Show($"Ошибка загрузки клиентов: {ex.Status.Detail}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task FilterClients(string searchText)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(searchText))
                {
                    await LoadClientsAsync();
                    return;
                }

                var response = await _clientService.GetAllClientsAsync(new Empty());

                var filteredClients = response.Clients
                    .Where(c =>
                        (c.LastName?.Contains(searchText, StringComparison.OrdinalIgnoreCase) ?? false) ||
                        (c.FirstName?.Contains(searchText, StringComparison.OrdinalIgnoreCase) ?? false) ||
                        (c.MiddleName?.Contains(searchText, StringComparison.OrdinalIgnoreCase) ?? false) ||
                        (c.Phone?.Contains(searchText) ?? false) ||
                        ($"{c.PassportSeries} {c.PassportNumber}".Contains(searchText)) ||
                        (c.Email?.Contains(searchText, StringComparison.OrdinalIgnoreCase) ?? false))
                    .ToList();

                UpdateDataGridView(filteredClients);
            }
            catch (RpcException ex)
            {
                MessageBox.Show($"Ошибка фильтрации: {ex.Status.Detail}");
            }
        }

        private void UpdateDataGridView(System.Collections.Generic.IEnumerable<ClientResponse> clients)
        {
            try
            {
                dataGridViewClients.Rows.Clear();

                foreach (var client in clients)
                {
                    dataGridViewClients.Rows.Add(
                        client.Id,
                        client.LastName,
                        client.FirstName,
                        client.MiddleName,
                        FormatPhone(client.Phone),
                        $"{client.PassportSeries} {client.PassportNumber}",
                        client.Email
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка отображения данных: {ex.Message}");
            }
        }

        private string FormatPhone(string phone)
        {
            if (phone != null && phone.Length == 12 && phone.StartsWith("+7"))
            {
                return $"+7({phone.Substring(2, 3)}){phone.Substring(5, 3)}-{phone.Substring(8, 2)}-{phone.Substring(10, 2)}";
            }
            return phone;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            var addForm = new AddClient(_channel);
            addForm.ClientAdded += async () => await LoadClientsAsync();
            addForm.ShowDialog();
        }

        private async void btnEdit_Click(object sender, EventArgs e)
        {
            if (dataGridViewClients.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите клиента для редактирования",
                    "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var selectedRow = dataGridViewClients.SelectedRows[0];
            var clientId = (int)selectedRow.Cells["Id"].Value;

            try
            {
                var response = await _clientService.GetClientAsync(new GetClientRequest { Id = clientId });

                if (response.Success)
                {
                    var editForm = new EditClient(_channel, clientId, response);
                    editForm.ClientUpdated += async () => await LoadClientsAsync();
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
                MessageBox.Show($"Ошибка получения данных клиента: {ex.Status.Detail}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridViewClients.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите клиента для удаления",
                    "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var selectedRow = dataGridViewClients.SelectedRows[0];
            var clientId = (int)selectedRow.Cells["Id"].Value;
            var clientName = $"{selectedRow.Cells["LastName"].Value} {selectedRow.Cells["FirstName"].Value}";

            if (MessageBox.Show($"Удалить клиента {clientName}?",
                "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    var response = await _clientService.DeleteClientAsync(new GetClientRequest { Id = clientId });

                    if (response.Success)
                    {
                        MessageBox.Show("Клиент удален", "Успех",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        await LoadClientsAsync();
                    }
                    else
                    {
                        MessageBox.Show(response.Message, "Ошибка",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (RpcException ex)
                {
                    MessageBox.Show($"Ошибка удаления: {ex.Status.Detail}",
                        "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void dataGridViewClients_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (!IsSelectionMode || e.RowIndex < 0) return;

            var selectedRow = dataGridViewClients.Rows[e.RowIndex];
            SelectedClientId = (int)selectedRow.Cells["Id"].Value;
            SelectedClientName = $"{selectedRow.Cells["LastName"].Value} {selectedRow.Cells["FirstName"].Value} {selectedRow.Cells["MiddleName"].Value}".Trim();

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}