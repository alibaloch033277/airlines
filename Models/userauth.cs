using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models
{
    
    public class userauth
    {
        [Key]
        public int id { get; set; }

        [Required(ErrorMessage ="Name Is Required")]
        public string first_name { get; set; }

        [Required(ErrorMessage ="last name is required")]
        public string last_name { get; set; }

        [Required(ErrorMessage ="gender is required")]
        public string gender { get; set; }

        [Required(ErrorMessage ="age is required")]
        public int age { get; set; }

        [Required(ErrorMessage ="number is required")]
        public string number { get; set; }

        [Required(ErrorMessage ="address is required")]
        public string address { get; set; }

        [Required(ErrorMessage ="email is required")]
        public string email { get; set; }

        [Required(ErrorMessage ="password id required")]
        public string password { get; set; }

        public string role { get; set; } = "User";

        public string? CreditCardNumber { get; set; }

        public int SkyMiles { get; set; } = 0;
    }
}
