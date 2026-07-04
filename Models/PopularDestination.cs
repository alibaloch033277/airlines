using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models
{
    public class PopularDestination
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string CityName { get; set; }

        public string AirlineName { get; set; }

        public decimal StartingPrice { get; set; }

        public string ImageUrl { get; set; }
    }
}
