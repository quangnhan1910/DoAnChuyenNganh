using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QNTBus_Web.Data;
using QNTBus_Web.Models;
using System.Linq;

namespace QNTBus_Web.Controllers
{
    public class DonHangController : SecuredController
    {
        private readonly ApplicationDbContext _context;

        public DonHangController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            // Lấy thông tin user từ session
            var phone = HttpContext.Session.GetString("UserPhone");
            if (string.IsNullOrEmpty(phone))
            {
                return RedirectToAction("Index", "Home");
            }

            var user = _context.UserAccounts.FirstOrDefault(x => x.PhoneNumber == phone);
            if (user == null)
            {
                return RedirectToAction("Index", "Home");
            }

            // Load tất cả bookings của user
            var bookings = _context.Bookings
                .Include(b => b.Trip)
                    .ThenInclude(t => t.Route)
                .Include(b => b.Trip)
                    .ThenInclude(t => t.Bus)
                .Include(b => b.BookingSeats)
                    .ThenInclude(bs => bs.Seat)
                .Where(b => b.UserId == user.Id)
                .OrderByDescending(b => b.BookingDate)
                .ToList();

            return View(bookings);
        }

        // GET: DonHang/Details/5 - Chi tiết vé cho khách hàng
        public IActionResult Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            // Lấy thông tin user từ session
            var phone = HttpContext.Session.GetString("UserPhone");
            if (string.IsNullOrEmpty(phone))
            {
                return RedirectToAction("Index", "Home");
            }

            var user = _context.UserAccounts.FirstOrDefault(x => x.PhoneNumber == phone);
            if (user == null)
            {
                return RedirectToAction("Index", "Home");
            }

            // Load booking với đầy đủ thông tin
            var booking = _context.Bookings
                .Include(b => b.Trip)
                    .ThenInclude(t => t.Route)
                .Include(b => b.Trip)
                    .ThenInclude(t => t.Bus)
                .Include(b => b.Trip)
                    .ThenInclude(t => t.DepartureStation)
                .Include(b => b.Trip)
                    .ThenInclude(t => t.ArrivalStation)
                .Include(b => b.User)
                .Include(b => b.BookingSeats)
                    .ThenInclude(bs => bs.Seat)
                .FirstOrDefault(b => b.Id == id && b.UserId == user.Id);

            if (booking == null)
            {
                return NotFound();
            }

            // Load tất cả ghế của xe để hiển thị sơ đồ
            if (booking.Trip?.BusId > 0)
            {
                var allSeats = _context.BusSeats
                    .Where(s => s.BusId == booking.Trip.BusId && s.IsActive)
                    .OrderBy(s => s.OrderNo)
                    .ToList();
                ViewBag.AllSeats = allSeats;
            }

            return View(booking);
        }
    }
}
