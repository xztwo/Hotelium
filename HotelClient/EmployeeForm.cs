using System;
using System.Windows.Forms;
using Grpc.Core;
using HotelServer.Auth;
using HotelServer.Cmn;

namespace HotelClient
{
    public partial class EmployeeForm : Form
    {
        private readonly AuthService.AuthServiceClient _client;
        private readonly ChannelBase _channel;

        public EmployeeForm()
        {
            InitializeComponent();

            // Инициализация gRPC канала и клиента
            _channel = ChannelManager.GetChannel("Auth");
            _client = new AuthService.AuthServiceClient(_channel);

            ConfigureDataGridView();
            LoadEmployees();
        }

        private void ConfigureDataGridView()
        {
            dataGridView1.AutoGenerateColumns = false;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            // Настраиваем колонки
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Id",
                DataPropertyName = "Id",
                HeaderText = "ID",
                Visible = false
            });

            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Username",
                DataPropertyName = "Username",
                HeaderText = "Логин",
                Width = 150
            });

            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Role",
                DataPropertyName = "Role",
                HeaderText = "Роль",
                Width = 120
            });
        }

        private async void LoadEmployees()
        {
            try
            {
                var response = await _client.GetAllUsersAsync(new Empty());
                dataGridView1.DataSource = response.Users;
            }
            catch (RpcException ex)
            {
                MessageBox.Show($"Ошибка загрузки сотрудников: {ex.Status.Detail}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnAdd_Click(object sender, EventArgs e)
        {
            using var addForm = new AddEmployee(_channel); // Передаем канал

            if (addForm.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    var request = new CreateUserRequest
                    {
                        Username = addForm.Username,
                        Password = addForm.Password,
                        Role = addForm.Role
                    };

                    await _client.CreateUserAsync(request);
                    LoadEmployees(); // Обновляем список
                }
                catch (RpcException ex)
                {
                    MessageBox.Show($"Ошибка создания сотрудника: {ex.Status.Detail}",
                        "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private async void btnEdit_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0) return;

            var user = (User)dataGridView1.SelectedRows[0].DataBoundItem;

            using var editForm = new EditEmployee(_channel, user);
            if (editForm.ShowDialog() == DialogResult.OK)
            {
                LoadEmployees(); // Обновляем список
            }
        }

        private async void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0) return;

            var user = (User)dataGridView1.SelectedRows[0].DataBoundItem;
            var confirm = MessageBox.Show(
                $"Удалить сотрудника {user.Username}?",
                "Подтверждение удаления",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes) return;

            try
            {
                await _client.DeleteUserAsync(new DeleteUserRequest { Id = user.Id });
                LoadEmployees(); // Обновляем список
            }
            catch (RpcException ex)
            {
                MessageBox.Show($"Ошибка удаления сотрудника: {ex.Status.Detail}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void EmployeeForm_FormClosed(object sender, FormClosedEventArgs e)
        {

        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _channel?.ShutdownAsync().Wait();
            base.OnFormClosed(e);
        }

        private async void btnResetPassword_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0) return;

            var user = (User)dataGridView1.SelectedRows[0].DataBoundItem;

            using var resetForm = new ResetPasswordForm(user.Id);
            if (resetForm.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    var response = await _client.ResetPasswordAsync(new ResetPasswordRequest
                    {
                        UserId = user.Id,
                        NewPassword = resetForm.NewPassword // Можно оставить пустым для автогенерации
                    });

                    MessageBox.Show($"Пароль сброшен! Новый пароль: {response.NewPassword}",
                        "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (RpcException ex)
                {
                    MessageBox.Show($"Ошибка: {ex.Status.Detail}",
                        "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
