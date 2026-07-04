using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models
{
    public class Addflight
    {
        [Key]

        public int Id { get; set; }

        [Required(ErrorMessage = "Flight Number is required")]
        public string FlightNumber { get; set; }

        [Required(ErrorMessage = "Airline name is required")]
        public string AirlineName { get; set; }

        [Required(ErrorMessage = "FromCity is required")]
        public string FromCity { get; set; }

        [Required(ErrorMessage = "ToCity is required")]
        public string ToCity { get; set; }

        [Required(ErrorMessage = "DepartureTime is required")]
        public DateTime DepartureTime { get; set; }

        [Required(ErrorMessage = "ArrivalTime is required")]
        public DateTime ArrivalTime { get; set; }

        [Required(ErrorMessage = "EconomySeats is required")]
        public int EconomySeats { get; set; }

        [Required(ErrorMessage = "EconomyPrice is required")]
        public decimal EconomyPrice { get; set; }

        [Required(ErrorMessage = "BusinessSeats is required")]
        public int BusinessSeats { get; set; }

        [Required(ErrorMessage = "BusinessPrice is required")]
        public decimal BusinessPrice { get; set; }

        [Required(ErrorMessage = "Status is required")]
        public string Status { get; set; }
    }
}
