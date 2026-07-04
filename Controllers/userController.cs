using Microsoft.AspNetCore.Mvc;
using System.Globalization;
using WebApplication1.database;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    public class UserController : Controller
    {
        private readonly sqlserver db;

        public UserController(sqlserver db)
        {
            this.db = db;
        }

        public IActionResult Index() {
            var popular = db.PopularDestinations.ToList();
            
            ViewBag.FromCities = db.Addflight.Select(x => x.FromCity).Distinct().ToList();
            ViewBag.ToCities = db.Addflight.Select(x => x.ToCity).Distinct().ToList();
            
            return View(popular); 
        }
        [HttpGet]
        public IActionResult Booking(string FlightNumber, string ClassType)
        {
            var userId = HttpContext.Session.GetInt32("userid");
            if (userId == null) return RedirectToAction("Login", "User");
            
            var user = db.userauth.FirstOrDefault(x => x.id == userId);
            var flight = db.Addflight.FirstOrDefault(x => x.FlightNumber == FlightNumber);
            
            if (flight == null || user == null) return RedirectToAction("Results");

            ViewBag.User = user;
            ViewBag.ClassType = ClassType;
            ViewBag.Price = ClassType == "Economy" ? flight.EconomyPrice : flight.BusinessPrice;
            ViewBag.Taxes = ViewBag.Price * 0.10m;
            ViewBag.Total = ViewBag.Price + ViewBag.Taxes;
            
            return View(flight);
        }
        public IActionResult Confirmation() { return View(); }
        public IActionResult ConfirmTicket() { return View(); }
        public IActionResult FlightStatus(string flightNumber) { 
            var userId = HttpContext.Session.GetInt32("userid");
            List<Addflight> myFlights = new List<Addflight>();

            if (userId != null) {
                var bookedFlightNumbers = db.Booking.Where(x => x.UserId == userId && x.Status != "Cancelled").Select(x => x.FlightNumber).Distinct().ToList();
                myFlights = db.Addflight.Where(x => bookedFlightNumbers.Contains(x.FlightNumber)).ToList();
            }

            ViewBag.MyFlights = myFlights;

            if(string.IsNullOrEmpty(flightNumber)) return View(null);
            var flight = db.Addflight.FirstOrDefault(x => x.FlightNumber == flightNumber);
            return View(flight); 
        }
        public IActionResult Login() { return View(); }
        public IActionResult Register() { return View(); }
        public IActionResult MyTickets() { 
            var userId = HttpContext.Session.GetInt32("userid");
            if (userId == null) return RedirectToAction("Login", "User");
            var bookings = db.Booking.Where(x => x.UserId == userId).OrderByDescending(x => x.BookingDate).ToList();
            
            var flightNumbers = bookings.Select(b => b.FlightNumber).Distinct().ToList();
            ViewBag.Flights = db.Addflight.Where(f => flightNumbers.Contains(f.FlightNumber)).ToList();
            
            return View(bookings); 
        }
        public IActionResult Profile()
        {
            var id = HttpContext.Session.GetInt32("userid");

            if (id == null)
            {
                return RedirectToAction("Login", "User");
            }

            var user = db.userauth.FirstOrDefault(x => x.id == id);

            return View(user);
        }
        public IActionResult Reschedule() { return View(); }
        public IActionResult Results(string origin, string destination, DateTime? departure) { 
            var query = db.Addflight.AsQueryable();
            if (!string.IsNullOrEmpty(origin)) query = query.Where(x => x.FromCity.Contains(origin));
            if (!string.IsNullOrEmpty(destination)) query = query.Where(x => x.ToCity.Contains(destination));
            if (departure.HasValue) query = query.Where(x => x.DepartureTime.Date == departure.Value.Date);
            return View(query.ToList()); 
        }
        public IActionResult Cancel() { return View(); }

        [HttpPost]
        public IActionResult Register(userauth u)
        {
            if (u.age <= 0) { ViewBag.age = "Age must be greter than 0"; }
            if (string.IsNullOrEmpty(u.number) || u.number.Length != 11) { ViewBag.number = "number must be 11 digits"; }
            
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
                return RedirectToAction("Login", "User");
            }
            return View();
        }

        //if (string.IsNullOrEmpty(u.address) ){ ViewBag.address = "Address Is Required"; }
        //if (string.IsNullOrEmpty(u.emial)) { ViewBag.email = "Email Is Required"; }
        //if (string.IsNullOrEmpty(u.password)) { ViewBag.password = "Password Is Required"; }

        // login work started here //

        [HttpPost]
        public IActionResult Login(userauth u)
        {
            var userinfo = db.userauth.FirstOrDefault(
                x => x.email == u.email && x.password == u.password
            );

            if (userinfo != null)
            {
                // ?? SESSION SET (IMPORTANT)
                HttpContext.Session.SetInt32("userid", userinfo.id);
                HttpContext.Session.SetString("username", userinfo.first_name);

                if (userinfo.role == "Admin")
                    return RedirectToAction("Dashboard", "admin");

                else if (userinfo.role == "Clerk")
                    return RedirectToAction("Dashboard", "Clerk");

                else
                    return RedirectToAction("Index", "User");
            }

            ViewBag.loginmsg = "Invalid email or password";
            ViewBag.loginms = "please enter valid email or password";
            return View();
        }

        public IActionResult Logout () {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");


        }

        

        [HttpPost]
        public IActionResult Booking(string FlightNumber, string ClassType, string type = "buy")
        {
            var userId = HttpContext.Session.GetInt32("userid");
            var userName = HttpContext.Session.GetString("username");

            if (userId == null || string.IsNullOrEmpty(userName)) return RedirectToAction("Login", "User");

            var flight = db.Addflight.FirstOrDefault(x => x.FlightNumber == FlightNumber);
            if (flight == null) return RedirectToAction("Results");

            decimal price = 0;
            if (ClassType == "Economy")
            {
                if (flight.EconomySeats <= 0) { TempData["msg"] = "Economy Seats Full"; return RedirectToAction("Results"); }
                flight.EconomySeats--;
                price = flight.EconomyPrice;
            }
            else
            {
                if (flight.BusinessSeats <= 0) { TempData["msg"] = "Business Seats Full"; return RedirectToAction("Results"); }
                flight.BusinessSeats--;
                price = flight.BusinessPrice;
            }

            Booking b = new Booking
            {
                UserId = userId.Value,
                UserName = userName,
                FlightNumber = flight.FlightNumber,
                AirlineName = flight.AirlineName,
                ClassType = ClassType,
                BookingDate = DateTime.Now,
                TotalPrice = price,
                PassengersCount = 1,
                Status = type == "block" ? "Blocked" : "Confirmed"
            };

            if (type == "block")
                b.BlockingNumber = "BLK-" + new Random().Next(10000, 99999);
            else
            {
                b.ConfirmationNumber = "CNF-" + new Random().Next(10000, 99999);
                var u = db.userauth.FirstOrDefault(x => x.id == userId);
                if (u != null) u.SkyMiles += 1000; // Give points
            }

            db.Booking.Add(b);
            db.SaveChanges();

            TempData["SuccessMsg"] = type == "block" ? $"Ticket Blocked! Your Blocking Number is {b.BlockingNumber}" : $"Ticket Confirmed! Your Confirmation Number is {b.ConfirmationNumber}";
            return RedirectToAction("MyTickets");
        }

        [HttpPost]
        public IActionResult ConfirmTicket(string blockingNumber)
        {
            var b = db.Booking.FirstOrDefault(x => x.BlockingNumber == blockingNumber && x.Status == "Blocked");
            if (b == null) { TempData["msg"] = "Invalid Blocking Number"; return View(); }

            b.Status = "Confirmed";
            b.ConfirmationNumber = "CNF-" + new Random().Next(10000, 99999);
            
            var u = db.userauth.FirstOrDefault(x => x.id == b.UserId);
            if (u != null) u.SkyMiles += 1000;

            db.SaveChanges();
            TempData["SuccessMsg"] = $"Payment Successful! Ticket Confirmed. Confirmation Number: {b.ConfirmationNumber}";
            return RedirectToAction("MyTickets");
        }

        [HttpPost]
        public IActionResult Cancel(string ticketNumber)
        {
            var b = db.Booking.FirstOrDefault(x => (x.ConfirmationNumber == ticketNumber || x.BlockingNumber == ticketNumber) && x.Status != "Cancelled");
            if (b == null) { TempData["msg"] = "Invalid Ticket Number"; return View(); }

            b.Status = "Cancelled";
            var flight = db.Addflight.FirstOrDefault(x => x.FlightNumber == b.FlightNumber);
            if (flight != null)
            {
                if (b.ClassType == "Economy") flight.EconomySeats += b.PassengersCount;
                else flight.BusinessSeats += b.PassengersCount;
            }

            if (b.ConfirmationNumber != null)
            {
                var u = db.userauth.FirstOrDefault(x => x.id == b.UserId);
                if (u != null) u.SkyMiles -= 1000; // Deduct points
            }

            db.SaveChanges();
            TempData["SuccessMsg"] = "Ticket Cancelled Successfully and Seats freed up.";
            return RedirectToAction("MyTickets");
        }



        [HttpPost]
        public IActionResult Reschedule(string ticketNumber, DateTime newDate)
        {
            var b = db.Booking.FirstOrDefault(x => x.ConfirmationNumber == ticketNumber && x.Status == "Confirmed");
            if (b == null) { TempData["msg"] = "Invalid Ticket Number or not Confirmed"; return View(); }

            // Here we would normally check if the flight is available on newDate.
            // For now, we update the booking date and simulate a reschedule fee if any.
            b.BookingDate = newDate;
            db.SaveChanges();

            TempData["SuccessMsg"] = $"Ticket Rescheduled successfully to {newDate.ToString("yyyy-MM-dd")}.";
            return RedirectToAction("MyTickets");
        }

        [HttpPost]
        public IActionResult Profile(userauth u)
        {
            var id = HttpContext.Session.GetInt32("userid");
            if (id == null) return RedirectToAction("Login", "User");

            var user = db.userauth.FirstOrDefault(x => x.id == id);
            if (user != null)
            {
                user.first_name = u.first_name;
                user.last_name = u.last_name;
                user.address = u.address;
                user.number = u.number;
                user.CreditCardNumber = u.CreditCardNumber;
                db.SaveChanges();
                TempData["SuccessMsg"] = "Profile Updated Successfully!";
            }
            return RedirectToAction("Profile");
        }
    }
}
