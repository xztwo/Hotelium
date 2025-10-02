namespace HotelServer.Client.Models
{
    public class Clients
    {
        public int Id { get; set; }
        public required string LastName { get; set; }
        public required string FirstName { get; set; }
        public string? MiddleName { get; set; }
        public required string Phone { get; set; }
        public string? PassportSeries { get; set; }
        public string? PassportNumber { get; set; }
        public string? Email { get; set; }
        public string? PasswordHash { get; set; }
    }
}