using Grpc.Core;
using HotelServer.Client;
using System;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace HotelClient
{
    public partial class AddClient : Form
    {
        public event Action? ClientAdded;
        private readonly ClientService.ClientServiceClient _clientService;

        public AddClient(ChannelBase channel)
        {
            InitializeComponent();
            _clientService = new ClientService.ClientServiceClient(channel);
            SetupForm();
        }

        private void SetupForm()
        {
            // Настройка MaskedTextBox для телефона
            mtbPhone.Mask = "+7(000) 000-00-00";
            mtbPhone.PromptChar = '_';
            mtbPhone.TextMaskFormat = MaskFormat.IncludeLiterals;
            mtbPhone.ValidatingType = typeof(string);

            // Автоматический выбор всего текста при входе в поле
            mtbPhone.Enter += (s, e) => mtbPhone.SelectAll();

            // Настройка валидации для паспортных данных
            txtPassportSeries.KeyPress += NumericOnlyKeyPress;
            txtPassportNumber.KeyPress += NumericOnlyKeyPress;

            // Настройка кнопок
            btnAdd.Click += AddClient_Click;
            btnCancel.Click += (s, e) => Close();
        }

        private async void AddClient_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs())
                return;

            btnAdd.Enabled = false;

            try
            {
                var request = new ClientRequest
                {
                    LastName = txtLastName.Text.Trim(),
                    FirstName = txtFirstName.Text.Trim(),
                    MiddleName = txtMiddleName.Text.Trim(),
                    Phone = NormalizePhone(mtbPhone.Text),
                    PassportSeries = txtPassportSeries.Text,
                    PassportNumber = txtPassportNumber.Text,
                    Email = txtEmail.Text.Trim().ToLower()
                };

                var response = await _clientService.AddClientAsync(request);

                if (response.Success)
                {
                    MessageBox.Show("Клиент добавлен", "Успех",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClientAdded?.Invoke();
                    DialogResult = DialogResult.OK;
                }
                else
                {
                    MessageBox.Show(response.Message, "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (RpcException ex)
            {
                MessageBox.Show($"Ошибка связи: {ex.Status.Detail}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnAdd.Enabled = true;
            }
        }

        private bool ValidateInputs()
        {
            if (string.IsNullOrWhiteSpace(txtLastName.Text))
            {
                ShowError("Введите фамилию", txtLastName);
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtFirstName.Text))
            {
                ShowError("Введите имя", txtFirstName);
                return false;
            }

            // Проверка что номер телефона введен полностью
            if (!mtbPhone.MaskCompleted)
            {
                ShowError("Введите номер телефона полностью", mtbPhone);
                return false;
            }

            if (txtPassportSeries.Text.Length != 4)
            {
                ShowError("Серия паспорта должна содержать 4 цифры", txtPassportSeries);
                return false;
            }

            if (txtPassportNumber.Text.Length != 6)
            {
                ShowError("Номер паспорта должен содержать 6 цифр", txtPassportNumber);
                return false;
            }

            if (!string.IsNullOrWhiteSpace(txtEmail.Text) && !IsValidEmail(txtEmail.Text))
            {
                ShowError("Введите корректный email", txtEmail);
                return false;
            }

            return true;
        }

        private void ShowError(string message, Control control)
        {
            MessageBox.Show(message, "Ошибка ввода",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            control.Focus();
            if (control is TextBox textBox)
            {
                textBox.SelectAll();
            }
        }

        private void NumericOnlyKeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != '\b')
            {
                e.Handled = true;
            }
        }

        private string NormalizePhone(string phone)
        {
            // Удаляем все нецифровые символы, кроме +
            return new string(phone.Where(c => char.IsDigit(c) || c == '+').ToArray());
        }

        private bool IsValidEmail(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }

        private void lblEmail_Click(object sender, EventArgs e)
        {

        }
    }
}