using Grpc.Core;

namespace HotelClient
{
    public partial class AdminMenuForm : Form
    {
        public AdminMenuForm()
        {
            InitializeComponent();

            label3.Cursor = Cursors.Hand;
        }
        private void button2_Click(object sender, EventArgs e)
        {
            var channel = ChannelManager.GetChannel("Booking");

            var bookingForm = new BookingForm(channel);
            bookingForm.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            var channel = ChannelManager.GetChannel("Client");

            var clientsForm = new ClientsViewForm(channel);
            clientsForm.ShowDialog();
        }

        private void label3_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Вы уверены, что хотите выйти?", "Подтверждение",
                MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                Close();
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            var bookingChannel = ChannelManager.GetChannel("Booking");
            var clientChannel = ChannelManager.GetChannel("Client");
            var bookconfForm = new BookingConfForm(bookingChannel, clientChannel);
            bookconfForm.Show();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            var accomForm = new AccomForm();
            accomForm.Show();
        }
    }
}