using Grpc.Core;
using HotelServer.Auth;


namespace HotelClient
{
    public partial class AuthForm : Form
    {
        public AuthForm()
        {
            InitializeComponent();
        }

        private async void btnLogin_Click(object sender, EventArgs e)
        {
            try
            {
                btnLogin.Enabled = false;
                lblResult.Text = "Авторизация...";
                lblResult.ForeColor = Color.Black;

                var channel = ChannelManager.GetChannel("Auth");
                var authClient = new AuthService.AuthServiceClient(channel);

                var request = new LoginRequest
                {
                    Username = txtUsername.Text.Trim(),
                    Password = txtPassword.Text
                };

                var response = await authClient.LoginAsync(request);

                if (response.Success)
                {
                    OpenRoleSpecificForm(response.Role);
                }
                else
                {
                    lblResult.Text = response.Message;
                    lblResult.ForeColor = Color.Red;
                }
            }
            catch (RpcException ex)
            {
                lblResult.Text = $"Ошибка соединения: {ex.Status.Detail}";
            }
            finally
            {
                btnLogin.Enabled = true;
            }
        }

        private void OpenRoleSpecificForm(string role)
        {
            Hide();

            switch (role)
            {
                case "admin":
                    var adminForm = new AdminMenuForm();
                    adminForm.FormClosed += (s, args) => ShowAndReset();
                    adminForm.Show();
                    break;

                case "cleaner":
                    var cleaningChannel = ChannelManager.GetChannel("Cleaning");
                    var cleanerForm = new CleanerForm(cleaningChannel);
                    cleanerForm.FormClosed += (s, args) => ShowAndReset();
                    cleanerForm.Show();
                    break;

                case "repairman":
                    // Создаем канал для сервиса Repair
                    var repairChannel = ChannelManager.GetChannel("Repair");
                    var repairmanForm = new RepairmanForm(repairChannel);
                    repairmanForm.FormClosed += (s, args) => ShowAndReset();
                    repairmanForm.Show();
                    break;

                case "sysadmin":
                    var sysadminForm = new SysAdminMenuForm();
                    sysadminForm.FormClosed += (s, args) => ShowAndReset();
                    sysadminForm.Show();
                    break;

                default:
                    MessageBox.Show("Неизвестная роль пользователя", "Ошибка");
                    ShowAndReset();
                    break;
            }
        }

        // Вынес общий код в отдельный метод
        private void ShowAndReset()
        {
            Show();
            txtUsername.Text = "";
            txtPassword.Text = "";
            lblResult.Text = "";
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            ChannelManager.ShutdownAll();
            base.OnFormClosing(e);
        }
    }
}