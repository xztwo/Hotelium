using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HotelClient
{
    public partial class ResetPasswordForm : Form
    {
        public string NewPassword => txtPassword.Text;
        public int UserId { get; }

        public ResetPasswordForm(int userId)
        {
            InitializeComponent();
            UserId = userId;
            lblUserId.Text = $"Сброс пароля для ID: {userId}";
            txtPassword.PasswordChar = '*'; // Скрываем ввод пароля
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Введите новый пароль или сгенерируйте его",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (txtPassword.Text.Length < 8)
            {
                MessageBox.Show("Пароль должен содержать минимум 8 символов",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnGenerate_Click(object sender, EventArgs e)
        {
            txtPassword.Text = GenerateStrongPassword();
            MessageBox.Show("Пароль сгенерирован. Скопируйте его перед сохранением!",
                "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private string GenerateStrongPassword()
        {
            const string lowers = "abcdefghijkmnopqrstuvwxyz";
            const string uppers = "ABCDEFGHJKLMNOPQRSTUVWXYZ";
            const string digits = "0123456789";

            var random = new Random();
            var password = new char[10];

            // Гарантируем хотя бы по одному символу из каждой группы
            password[0] = lowers[random.Next(lowers.Length)];
            password[1] = uppers[random.Next(uppers.Length)];
            password[2] = digits[random.Next(digits.Length)];

            // Остальные символы
            const string allChars = lowers + uppers + digits;
            for (int i = 3; i < password.Length; i++)
            {
                password[i] = allChars[random.Next(allChars.Length)];
            }

            // Перемешиваем
            return new string(password.OrderBy(x => random.Next()).ToArray());
        }
    }
}
