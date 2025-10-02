using Grpc.Core;
using HotelServer.Client;
using HotelServer.Cmn;

namespace HotelClient
{
    public partial class SelectClientForm : Form
    {
        public string SelectedClientName { get; private set; }
        public int SelectedClientId { get; private set; }
        private readonly ClientService.ClientServiceClient _clientService;

        public SelectClientForm(ChannelBase channel, int? currentClientId = null)
        {
            InitializeComponent();
            _clientService = new ClientService.ClientServiceClient(channel);
            SelectedClientId = currentClientId ?? 0;
            ConfigureDataGridView();
            LoadClients();
        }

        private void ConfigureDataGridView()
        {
            dataGridView1.Columns.Clear();

            dataGridView1.Columns.Add("Id", "ID");
            dataGridView1.Columns.Add("FullName", "ФИО");
            dataGridView1.Columns.Add("Phone", "Телефон");
            dataGridView1.Columns.Add("Passport", "Паспорт");

            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.ReadOnly = true;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.Columns["Id"].Visible = false;
        }

        private async void LoadClients()
        {
            try
            {
                Cursor = Cursors.WaitCursor;
                dataGridView1.Enabled = false;

                var response = await _clientService.GetAllClientsAsync(
                    new Empty(),
                    deadline: DateTime.UtcNow.AddSeconds(5));

                dataGridView1.Rows.Clear();

                if (response?.Clients == null || response.Clients.Count == 0)
                {
                    MessageBox.Show("Список клиентов пуст", "Информация",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                foreach (var client in response.Clients.Where(c => c.Success))
                {
                    int rowIndex = dataGridView1.Rows.Add(
                        client.Id,
                        $"{client.LastName} {client.FirstName} {client.MiddleName}".Trim(),
                        client.Phone,
                        $"{client.PassportSeries} {client.PassportNumber}"
                    );

                    if (client.Id == SelectedClientId)
                    {
                        dataGridView1.Rows[rowIndex].Selected = true;
                    }
                }
            }
            catch (RpcException ex) when (ex.StatusCode == StatusCode.Unimplemented)
            {
                MessageBox.Show("Сервис клиентов не поддерживает эту операцию", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (RpcException ex)
            {
                MessageBox.Show($"Ошибка связи с сервером: {ex.Status.Detail}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Неожиданная ошибка: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor = Cursors.Default;
                dataGridView1.Enabled = true;
            }
        }

        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                SelectClient();
            }
        }

        private void SelectClient()
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                var row = dataGridView1.SelectedRows[0];
                SelectedClientId = (int)row.Cells["Id"].Value;
                SelectedClientName = row.Cells["FullName"].Value.ToString();
                DialogResult = DialogResult.OK;
                Close();
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}