using System;
using System.Windows.Forms;
using Grpc.Core;
using HotelServer.Auth;

namespace HotelClient
{
    public partial class AddEmployee : Form
    {
        private readonly ChannelBase _channel;
        private readonly AuthService.AuthServiceClient _client;

        public string Username => txtLogin.Text.Trim();
        public string Password => txtPassword.Text;
        public string Role => GetRoleInternalName();

        public AddEmployee(ChannelBase channel)
        {
            _channel = channel ?? throw new ArgumentNullException(nameof(channel));
            _client = new AuthService.AuthServiceClient(_channel);

            InitializeComponent();
            ConfigureForm();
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
            cmbRole.SelectedIndex = 0;

            // Настройка поля пароля
            txtPassword.PasswordChar = '*';
        }

        private string GetRoleInternalName()
        {
            if (cmbRole.SelectedItem == null) return "user";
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

            // Гарантируем сложность пароля
            password[0] = lowers[random.Next(lowers.Length)];
            password[1] = uppers[random.Next(uppers.Length)];
            password[2] = digits[random.Next(digits.Length)];
            password[3] = specials[random.Next(specials.Length)];

            // Остальные символы
            const string allChars = lowers + uppers + digits + specials;
            for (int i = 4; i < password.Length; i++)
            {
                password[i] = allChars[random.Next(allChars.Length)];
            }

            // Перемешиваем
            return new string(password.OrderBy(x => random.Next()).ToArray());
        }

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(Username))
            {
                ShowError("Введите логин пользователя");
                return false;
            }

            if (Username.Length < 4)
            {
                ShowError("Логин должен содержать минимум 4 символа");
                return false;
            }

            if (string.IsNullOrWhiteSpace(Password))
            {
                ShowError("Введите пароль или сгенерируйте его");
                return false;
            }

            if (Password.Length < 8)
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

        private void btnSave_Click_1(object sender, EventArgs e)
        {
            if (!ValidateInput())
                return;

            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnBack_Click_1(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            base.OnFormClosed(e);
            // Канал не закрываем - он управляется ChannelManager
        }

        private void btnGenerate_Click_1(object sender, EventArgs e)
        {
            txtPassword.Text = GenerateStrongPassword();
            MessageBox.Show("Пароль сгенерирован. Скопируйте его перед сохранением!",
                "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}