using Grpc.Core;

namespace HotelClient
{
    public partial class ChooseAccomForm : Form
    {
        private readonly ChannelBase _channel;

        public enum AccommodationChoice
        {
            None,
            WithBooking,
            WithoutBooking
        }

        public AccommodationChoice SelectedChoice { get; private set; } = AccommodationChoice.None;
        public int SelectedBookingId { get; private set; } = -1;

        public ChooseAccomForm(ChannelBase channel)
        {
            InitializeComponent();
            _channel = channel;
            StartPosition = FormStartPosition.CenterParent;

            btnWithBooking.Click += (s, e) =>
            {
                var bookingForm = new BookingForm(ChannelManager.GetChannel("Booking"), true);
                if (bookingForm.ShowDialog() == DialogResult.OK)
                {
                    SelectedChoice = AccommodationChoice.WithBooking;
                    SelectedBookingId = bookingForm.SelectedBookingId;
                    DialogResult = DialogResult.OK;
                    Close();
                }
            };

            btnWithoutBooking.Click += (s, e) =>
            {
                SelectedChoice = AccommodationChoice.WithoutBooking;
                DialogResult = DialogResult.OK;
                Close();
            };
        }
    }
}