using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using WebApplication1.database;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    public class ClerkController : Controller
    {
        private readonly sqlserver db;
        public ClerkController(sqlserver db) { this.db = db; }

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
            if (user == null || user.role != "Clerk")
            {
                context.Result = new RedirectToActionResult("Login", "User", null);
                return;
            }
        }

        public IActionResult Dashboard()
        {
            ViewBag.TotalBookings = db.Booking.Count();
            return View();
        }

        public IActionResult Passengers() { return View(db.userauth.Where(x => x.role == "User").ToList()); }
        
        public IActionResult Search(string query) {
            var flights = db.Addflight.AsQueryable();
            if(!string.IsNullOrEmpty(query)) flights = flights.Where(x => x.FromCity.Contains(query) || x.ToCity.Contains(query));
            return View(flights.ToList());
        }

        public IActionResult Tickets(string search) {
            var tickets = db.Booking.AsQueryable();
            if(!string.IsNullOrEmpty(search)) tickets = tickets.Where(x => x.ConfirmationNumber == search || x.BlockingNumber == search);
            return View(tickets.ToList());
        }

        [HttpPost]
        public IActionResult ConfirmTicket(int id) {
            var b = db.Booking.FirstOrDefault(x => x.Id == id);
            if(b != null) { b.Status = "Confirmed"; db.SaveChanges(); }
            return RedirectToAction("Tickets");
        }
        
        [HttpPost]
        public IActionResult CancelTicket(int id) {
            var b = db.Booking.FirstOrDefault(x => x.Id == id);
            if(b != null) { b.Status = "Cancelled"; db.SaveChanges(); }
            return RedirectToAction("Tickets");
        }
    }
}
