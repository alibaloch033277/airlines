namespace WebApplication1.Models
{
    public class Booking
    {
        public int Id { get; set; }

        public int UserId { get; set; }

        public string UserName { get; set; }

        public string FlightNumber { get; set; }

        public string AirlineName { get; set; }

        public string ClassType { get; set; }

        public DateTime BookingDate { get; set; }

        public string? Status { get; set; } // Blocked, Confirmed, Cancelled

        public string? BlockingNumber { get; set; }

        public string? ConfirmationNumber { get; set; }

        public decimal TotalPrice { get; set; }

        public int PassengersCount { get; set; } = 1;}
}
