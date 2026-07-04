using Microsoft.EntityFrameworkCore;
using WebApplication1.Models;

namespace WebApplication1.database
{
    public class sqlserver:DbContext
    {
        public sqlserver(DbContextOptions<sqlserver> options) : base(options) { }

        public DbSet<userauth> userauth { get; set; }

        public DbSet<Addflight> Addflight { get; set; }

        public DbSet<Booking> Booking { get; set; }

        public DbSet<PopularDestination> PopularDestinations { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<userauth>().HasData(
                   new userauth {
                   
                       id = 1,
                        first_name = "admin",
                        last_name = "Panel",
                        gender = "Male",
                        age = 30,
                        number = "033129002",
                        address = "KARACHI",
                       email = "admin@gmail.com",

                       password = "admin1010",

                       role = "Admin"
                   
                   
                   }

                );
        }

    }
}
