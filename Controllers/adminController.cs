using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using WebApplication1.database;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{



    public class AdminController : Controller
    {
        private readonly sqlserver db;
        private readonly IWebHostEnvironment env;
         
        public AdminController(sqlserver db, IWebHostEnvironment env)
        {
            this.db = db;
            this.env = env;
        }

        public override void OnActionExecuting(ActionExecutingContext context)
        {
            base.OnActionExecuting(context);
            var id = HttpContext.Session.GetInt32("userid");
            if (id == null)
            {
                context.Result = new RedirectToActionResult("Login", "User", null);
                return;
            }
            var user = db.userauth.FirstOrDefault(x => x.id == id);
            if (user == null || user.role != "Admin")
            {
                context.Result = new RedirectToActionResult("Login", "User", null);
                return;
            }
        }

        public IActionResult Clerks()
        {
            var clerks = db.userauth.Where(x => x.role == "Clerk").ToList();
            return View(clerks);
        }

        public IActionResult Dashboard()
        {


            var totalRevenue = db.Booking.Where(b => b.Status == "Confirmed").Sum(b => (decimal?)b.TotalPrice) ?? 0;
            var activeFlights = db.Addflight.Count(f => f.DepartureTime > DateTime.Now);
            var newBookings = db.Booking.Count();
            var totalUsers = db.userauth.Count(u => u.role == "User");
            var recentReservations = db.Booking.OrderByDescending(b => b.BookingDate).Take(10).ToList();

            ViewBag.TotalRevenue = totalRevenue;
            ViewBag.ActiveFlights = activeFlights;
            ViewBag.NewBookings = newBookings;
            ViewBag.TotalUsers = totalUsers;

            return View(recentReservations);
        }

        public IActionResult AddFlight()
        {
            return View();
        }

        [HttpPost]
        public IActionResult AddFlight(Addflight a)
        {
            if(ModelState.IsValid)
            {
                a.Status = "Active";
                db.Addflight.Add(a);
                db.SaveChanges();
                ModelState.Clear();
                return RedirectToAction("Flight");
            }
            return View();
        }

        public IActionResult DeleteFlight(int id)
        {
            var f = db.Addflight.FirstOrDefault(x => x.Id == id);
            if(f != null) { db.Addflight.Remove(f); db.SaveChanges(); }
            return RedirectToAction("Flight");
        }

        public IActionResult EditFlight(int id)
        {
            var f = db.Addflight.FirstOrDefault(x => x.Id == id);
            if(f == null) return RedirectToAction("Flight");
            return View(f);
        }

        [HttpPost]
        public IActionResult EditFlight(Addflight a)
        {
            if(ModelState.IsValid)
            {
                var f = db.Addflight.FirstOrDefault(x => x.Id == a.Id);
                if(f != null)
                {
                    f.FlightNumber  = a.FlightNumber;
                    f.AirlineName   = a.AirlineName;
                    f.FromCity      = a.FromCity;
                    f.ToCity        = a.ToCity;
                    f.DepartureTime = a.DepartureTime;
                    f.ArrivalTime   = a.ArrivalTime;
                    f.EconomySeats  = a.EconomySeats;
                    f.EconomyPrice  = a.EconomyPrice;
                    f.BusinessSeats = a.BusinessSeats;
                    f.BusinessPrice = a.BusinessPrice;
                    f.Status        = a.Status;
                    db.SaveChanges();
                }
                return RedirectToAction("Flight");
            }
            return View(a);
        }

        public IActionResult Flight() { 
            return View(db.Addflight.ToList()); 
        }

        public IActionResult Reports() { 
            ViewBag.Revenue = db.Booking.Where(b => b.Status == "Confirmed").Sum(b => (decimal?)b.TotalPrice) ?? 0;
            ViewBag.Popular = db.Addflight.Take(5).ToList();
            return View(); 
        }
        
        public IActionResult Reservations() { 
            return View(db.Booking.ToList()); 
        }
        
        public IActionResult Settings(){
            return View();
        }
        
        public IActionResult sett()
        {
            return View();
        }
       
        public IActionResult Users()
        {
            var users = db.userauth.Where(x => x.role == "User").ToList();
            return View(users);
        }

        [HttpPost]
        public IActionResult DeleteReservation(int id)
        {
            var res = db.Booking.FirstOrDefault(x => x.Id == id);
            if (res != null)
            {
                db.Booking.Remove(res);
                db.SaveChanges();
            }
            return RedirectToAction("Reservations");
        }

        [HttpPost]
        public IActionResult CancelReservation(int id)
        {
            var res = db.Booking.FirstOrDefault(x => x.Id == id);
            if(res != null) { 
                res.Status = "Cancelled"; 
                db.SaveChanges(); 
            }
            return RedirectToAction("Reservations");
        }

        [HttpPost]
        public IActionResult ConfirmReservation(int id)
        {
            var res = db.Booking.FirstOrDefault(x => x.Id == id);
            if(res != null) { 
                res.Status = "Confirmed"; 
                db.SaveChanges(); 
            }
            return RedirectToAction("Reservations");
        }

        public IActionResult PopularDestinations()
        {
            var destinations = db.PopularDestinations.ToList();
            return View(destinations);
        }

        public IActionResult AddPopularDestination()
        {
            ViewBag.AirlineNames = db.Addflight.Select(x => x.AirlineName).Distinct().ToList();
            return View();
        }

        [HttpPost]
        public IActionResult AddPopularDestination(PopularDestination p, IFormFile ImageFile)
        {
            if (ImageFile != null && ImageFile.Length > 0)
            {
                string uploadDir = Path.Combine(env.WebRootPath, "uploads");
                if (!Directory.Exists(uploadDir))
                {
                    Directory.CreateDirectory(uploadDir);
                }
                
                string uniqueFileName = Guid.NewGuid().ToString() + "_" + ImageFile.FileName;
                string filePath = Path.Combine(uploadDir, uniqueFileName);

                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    ImageFile.CopyTo(fileStream);
                }
                p.ImageUrl = "/uploads/" + uniqueFileName;
            }
            else
            {
                p.ImageUrl = "/flynext_assets/images/destination/paris.jpg";
            }

            db.PopularDestinations.Add(p);
            db.SaveChanges();

            return RedirectToAction("PopularDestinations");
        }

        [HttpPost]
        public IActionResult DeletePopularDestination(int id)
        {
            var dest = db.PopularDestinations.FirstOrDefault(x => x.Id == id);
            if (dest != null)
            {
                db.PopularDestinations.Remove(dest);
                db.SaveChanges();
            }
            return RedirectToAction("PopularDestinations");
        }

        public IActionResult EditPopularDestination(int id)
        {
            var dest = db.PopularDestinations.FirstOrDefault(x => x.Id == id);
            if (dest == null) return RedirectToAction("PopularDestinations");
            ViewBag.AirlineNames = db.Addflight.Select(x => x.AirlineName).Distinct().ToList();
            return View(dest);
        }

        [HttpPost]
        public IActionResult EditPopularDestination(PopularDestination p, IFormFile ImageFile)
        {
            var dest = db.PopularDestinations.FirstOrDefault(x => x.Id == p.Id);
            if (dest == null) return RedirectToAction("PopularDestinations");

            dest.CityName = p.CityName;
            dest.AirlineName = p.AirlineName;
            dest.StartingPrice = p.StartingPrice;

            if (ImageFile != null && ImageFile.Length > 0)
            {
                string uploadDir = Path.Combine(env.WebRootPath, "uploads");
                if (!Directory.Exists(uploadDir)) Directory.CreateDirectory(uploadDir);

                string uniqueFileName = Guid.NewGuid().ToString() + "_" + ImageFile.FileName;
                string filePath = Path.Combine(uploadDir, uniqueFileName);
                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    ImageFile.CopyTo(fileStream);
                }
                dest.ImageUrl = "/uploads/" + uniqueFileName;
            }

            db.SaveChanges();
            return RedirectToAction("PopularDestinations");
        }


        public IActionResult DeleteUser(int id)
        {
            var u = db.userauth.FirstOrDefault(x=> x.id == id);
            if(u != null) { 
                var role = u.role;
                db.userauth.Remove(u); 
                db.SaveChanges(); 
                if(role == "Clerk") return RedirectToAction("Clerks");
            }
            return RedirectToAction("Users");
        }

        public IActionResult EditAccount(int id)
        {
            var user = db.userauth.FirstOrDefault(x => x.id == id);
            if (user == null) return RedirectToAction("Dashboard");
            return View(user);
        }

        [HttpPost]
        public IActionResult EditAccount(userauth u)
        {
            var user = db.userauth.FirstOrDefault(x => x.id == u.id);
            if (user != null)
            {
                user.first_name = u.first_name;
                user.last_name = u.last_name;
                user.email = u.email;
                user.number = u.number;
                user.age = u.age;
                user.gender = u.gender;
                user.address = u.address;
                
                db.SaveChanges();

                if (user.role == "Clerk") return RedirectToAction("Clerks");
                return RedirectToAction("Users");
            }
            return RedirectToAction("Dashboard");
        }

        public IActionResult AddClerk() { return View(); }

        [HttpPost]
        public IActionResult AddClerk(userauth u)
        {

            if (u.age <= 0) { ViewBag.age = "Age must be greter than 0"; }
            ;
            if (string.IsNullOrEmpty(u.number) || u.number.Length != 11) { ViewBag.number = "number must be 11 digits"; }
            ;
            var checkemail = db.userauth.FirstOrDefault(x => x.email == u.email);
            if (checkemail != null)
            {
                ViewBag.checkemail = "this account already exist";
                return View();
            }
            if (ModelState.IsValid)
            {
                db.userauth.Add(u);
                db.SaveChanges();
                ModelState.Clear();
                return RedirectToAction("Clerks");

            }

            return View();
        }
        //[HttpPost]
        //public IActionResult deleteClerk()
        //{
        //    return View();
        //}

        //public IActionResult logout()
        //{
        //    HttpContext.Session.Clear();
        //    return RedirectToAction("Login");


        //}

    }
}
