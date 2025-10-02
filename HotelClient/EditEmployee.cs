using System;
using System.Windows.Forms;
using Grpc.Core;
using HotelServer.Auth;

namespace HotelClient
{
    public partial class EditEmployee : Form
    {
        private readonly ChannelBase _channel;
        private readonly AuthService.AuthServiceClient _client;
        private readonly User _originalUser;

        public string Username => txtLogin.Text.Trim();
        public string Role => GetRoleInternalName();
        public bool PasswordChanged => !string.IsNullOrEmpty(txtPassword.Text);
        public string NewPassword => txtPassword.Text;

        public EditEmployee(ChannelBase channel, User user)
        {
            _channel = channel ?? throw new ArgumentNullException(nameof(channel));
            _client = new AuthService.AuthServiceClient(_channel);
            _originalUser = user ?? throw new ArgumentNullException(nameof(user));

            InitializeComponent();
            ConfigureForm();
            LoadUserData();
        }

        private void ConfigureForm()
        {
            // Настройка ComboBox с ролями
            cmbRole.Items.AddRange(new[]
            {
                new { Text = "Администратор", Value = "admin" },
                new { Text = "Системный администратор", Value = "sysadmin" },
                new { Text = "Уборщик", Value = "cleaner" },
                new { Text = "Инженер", Value = "repairman" }
            });

            cmbRole.DisplayMember = "Text";
            cmbRole.ValueMember = "Value";

            // Настройка полей пароля
            txtPassword.PasswordChar = '*';
        }

        private void LoadUserData()
        {
            txtLogin.Text = _originalUser.Username;
            lblUserId.Text = $"{_originalUser.Username} (ID: {_originalUser.Id})";

            // Установка текущей роли
            foreach (dynamic item in cmbRole.Items)
            {
                if (item.Value == _originalUser.Role)
                {
                    cmbRole.SelectedItem = item;
                    break;
                }
            }
        }

        private string GetRoleInternalName()
        {
            if (cmbRole.SelectedItem == null) return _originalUser.Role;
            dynamic selected = cmbRole.SelectedItem;
            return selected.Value;
        }

        private string GenerateStrongPassword()
        {
            const string lowers = "abcdefghijkmnopqrstuvwxyz";
            const string uppers = "ABCDEFGHJKLMNOPQRSTUVWXYZ";
            const string digits = "0123456789";
            const string specials = "!@#$%^&*";

            var random = new Random();
            var password = new char[12];

            password[0] = lowers[random.Next(lowers.Length)];
            password[1] = uppers[random.Next(uppers.Length)];
            password[2] = digits[random.Next(digits.Length)];
            password[3] = specials[random.Next(specials.Length)];

            const string allChars = lowers + uppers + digits + specials;
            for (int i = 4; i < password.Length; i++)
            {
                password[i] = allChars[random.Next(allChars.Length)];
            }

            return new string(password.OrderBy(x => random.Next()).ToArray());
        }

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(Username))
            {
                ShowError("Введите логин пользователя");
                return false;
            }

            if (PasswordChanged && txtPassword.Text.Length < 8)
            {
                ShowError("Пароль должен содержать минимум 8 символов");
                return false;
            }

            return true;
        }

        private void ShowError(string message)
        {
            MessageBox.Show(message, "Ошибка ввода",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void btnGenerate_Click_1(object sender, EventArgs e)
        {
            txtPassword.Text = GenerateStrongPassword();
            MessageBox.Show("Пароль сгенерирован. Скопируйте его!",
                "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private async void btnSave_Click_1(object sender, EventArgs e)
        {
            if (!ValidateInput())
                return;

            try
            {
                var request = new UpdateUserRequest
                {
                    Id = _originalUser.Id,
                    Username = Username,
                    Role = Role,
                    NewPassword = PasswordChanged ? NewPassword : "" // Передаем пароль только если он изменен
                };

                await _client.UpdateUserAsync(request);

                MessageBox.Show("Данные сотрудника успешно обновлены",
                    "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (RpcException ex)
            {
                MessageBox.Show($"Ошибка обновления: {ex.Status.Detail}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnBack_Click_1(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}