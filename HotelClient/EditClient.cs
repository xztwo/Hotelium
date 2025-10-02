using Grpc.Core;
using HotelServer.Client;
using System;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace HotelClient
{
    public partial class EditClient : Form
    {
        public event Action ClientUpdated;
        private readonly ClientService.ClientServiceClient _clientService;
        private readonly int _clientId;

        public EditClient(ChannelBase channel, int clientId, ClientResponse clientData)
        {
            InitializeComponent();
            _clientService = new ClientService.ClientServiceClient(channel);
            _clientId = clientId;

            // Установка масок
            mtbPhone.Mask = "+7(000)000-00-00";

            // Заполнение полей
            txtLastName.Text = clientData.LastName;
            txtFirstName.Text = clientData.FirstName;
            txtMiddleName.Text = clientData.MiddleName;
            mtbPhone.Text = clientData.Phone;

            txtEmail.Text = clientData.Email;

            SetupForm();
        }

        private void SetupForm()
        {
            btnSave.Click += SaveClient_Click;
            btnCancel.Click += (s, e) => Close();
        }

        private async void SaveClient_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs())
                return;

            btnSave.Enabled = false;

            try
            {
                var request = new UpdateClientRequest
                {
                    Id = _clientId,
                    Client = new ClientRequest
                    {
                        LastName = txtLastName.Text.Trim(),
                        FirstName = txtFirstName.Text.Trim(),
                        MiddleName = txtMiddleName.Text.Trim(),
                        Phone = NormalizePhone(mtbPhone.Text),

                        Email = txtEmail.Text.Trim().ToLower()
                    }
                };

                var response = await _clientService.UpdateClientAsync(request);

                if (response.Success)
                {
                    MessageBox.Show("Данные сохранены", "Успех",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClientUpdated?.Invoke();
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
                btnSave.Enabled = true;
            }
        }

        private bool ValidateInputs()
        {
            if (string.IsNullOrWhiteSpace(txtLastName.Text))
            {
                ShowValidationError("Введите фамилию клиента", txtLastName);
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtFirstName.Text))
            {
                ShowValidationError("Введите имя клиента", txtFirstName);
                return false;
            }

            if (!mtbPhone.MaskCompleted)
            {
                ShowValidationError("Телефон должен быть в формате: +7(XXX)XXX-XX-XX", mtbPhone);
                return false;
            }

            if (!string.IsNullOrWhiteSpace(txtEmail.Text) && !IsValidEmail(txtEmail.Text))
            {
                ShowValidationError("Введите корректный email адрес", txtEmail);
                return false;
            }

            return true;
        }

        private void ShowValidationError(string message, Control control)
        {
            MessageBox.Show(message, "Ошибка ввода",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            control.Focus();
        }

        private string NormalizePhone(string phone)
        {
            return phone.Replace("(", "").Replace(")", "").Replace("-", "").Replace(" ", "");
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

        private void lblPassportNumber_Click(object sender, EventArgs e)
        {

        }
    }
}