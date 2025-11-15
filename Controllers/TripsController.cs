using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QNTBus_Web.Data;
using QNTBus_Web.Models;
using System.Linq;
using System;

namespace QNTBus_Web.Controllers
{
    public class TripsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public TripsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Trips/Search - Tìm kiếm chuyến xe (không cần đăng nhập)
        [HttpGet]
        public IActionResult Search(string fromLocation, string toLocation, DateTime? travelDate)
        {
            if (!string.IsNullOrEmpty(fromLocation) && !string.IsNullOrEmpty(toLocation) && travelDate.HasValue)
            {
                // Tìm các chuyến xe phù hợp
                var trips = _context.Trips
                    .Include(t => t.Route)
                    .Include(t => t.Bus)
                    .Include(t => t.DepartureStation)
                    .Include(t => t.ArrivalStation)
                    .Where(t => t.IsActive && t.Status == "MoBan" &&
                                t.Route != null &&
                                t.Route.FromLocation == fromLocation &&
                                t.Route.ToLocation == toLocation &&
                                t.DepartureTime.Date == travelDate.Value.Date)
                    .OrderBy(t => t.DepartureTime)
                    .ToList();

                ViewBag.FromLocation = fromLocation;
                ViewBag.ToLocation = toLocation;
                ViewBag.TravelDate = travelDate.Value;

                return View(trips);
            }

            // Nếu thiếu thông tin, quay về trang chủ
            return RedirectToAction("Index", "Home");
        }

        // GET: Trips/Details/5 - Cho khách hàng xem chi tiết chuyến xe (không cần đăng nhập)
        public IActionResult Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var trip = _context.Trips
                .Include(t => t.Route)
                .Include(t => t.Bus)
                .Include(t => t.DepartureStation)
                .Include(t => t.ArrivalStation)
                .FirstOrDefault(t => t.Id == id);

            if (trip == null || !trip.IsActive || trip.Status != "MoBan")
            {
                return NotFound();
            }

            // Load thông tin tài xế và phụ xe nếu có
            if (trip.DriverId.HasValue)
            {
                ViewBag.Driver = _context.Drivers.Find(trip.DriverId.Value);
            }

            if (trip.AssistantId.HasValue)
            {
                ViewBag.Assistant = _context.Drivers.Find(trip.AssistantId.Value);
            }

            // Load danh sách ghế của xe để hiển thị sơ đồ
            if (trip.BusId > 0)
            {
                var seats = _context.BusSeats
                    .Where(s => s.BusId == trip.BusId && s.IsActive)
                    .OrderBy(s => s.OrderNo)
                    .ToList();
                ViewBag.Seats = seats;
            }

            return View(trip);
        }

        // GET: Trips/Booking/5 - Trang đặt vé với sơ đồ ghế
        public IActionResult Booking(int? id, string seatIds)
        {
            if (id == null)
            {
                return NotFound();
            }

            var trip = _context.Trips
                .Include(t => t.Route)
                .Include(t => t.Bus)
                .Include(t => t.DepartureStation)
                .Include(t => t.ArrivalStation)
                .FirstOrDefault(t => t.Id == id);

            if (trip == null || !trip.IsActive || trip.Status != "MoBan")
            {
                return NotFound();
            }

            // Load danh sách ghế của xe
            var seats = _context.BusSeats
                .Where(s => s.BusId == trip.BusId && s.IsActive)
                .OrderBy(s => s.OrderNo)
                .ToList();

            ViewBag.Seats = seats;
            ViewBag.Trip = trip;
            
            // Parse seatIds từ query string
            List<int> selectedSeatIds = new List<int>();
            if (!string.IsNullOrEmpty(seatIds))
            {
                var ids = seatIds.Split(',', StringSplitOptions.RemoveEmptyEntries);
                foreach (var idStr in ids)
                {
                    if (int.TryParse(idStr, out int seatId))
                    {
                        selectedSeatIds.Add(seatId);
                    }
                }
            }
            ViewBag.SelectedSeatIds = selectedSeatIds;

            // Lấy thông tin user từ session
            var phone = HttpContext.Session.GetString("UserPhone");
            if (!string.IsNullOrEmpty(phone))
            {
                var user = _context.UserAccounts.FirstOrDefault(x => x.PhoneNumber == phone);
                ViewBag.User = user;
            }

            return View(trip);
        }

        // POST: Trips/ConfirmBooking - Xác nhận đặt vé
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ConfirmBooking(int tripId, string seatIds, string paymentMethod = "Counter")
        {
            // Kiểm tra đăng nhập
            var phone = HttpContext.Session.GetString("UserPhone");
            if (string.IsNullOrEmpty(phone))
            {
                TempData["ErrorMessage"] = "Vui lòng đăng nhập để đặt vé!";
                return RedirectToAction("Details", new { id = tripId });
            }

            var user = _context.UserAccounts.FirstOrDefault(x => x.PhoneNumber == phone);
            if (user == null)
            {
                TempData["ErrorMessage"] = "Không tìm thấy thông tin tài khoản!";
                return RedirectToAction("Details", new { id = tripId });
            }

            // Load chuyến xe
            var trip = _context.Trips
                .Include(t => t.Route)
                .Include(t => t.Bus)
                .FirstOrDefault(t => t.Id == tripId);

            if (trip == null || !trip.IsActive || trip.Status != "MoBan")
            {
                TempData["ErrorMessage"] = "Chuyến xe không hợp lệ hoặc đã ngừng bán!";
                return RedirectToAction("Search", "Trips");
            }

            // Parse seatIds
            List<int> selectedSeatIds = new List<int>();
            if (!string.IsNullOrEmpty(seatIds))
            {
                var ids = seatIds.Split(',', StringSplitOptions.RemoveEmptyEntries);
                foreach (var idStr in ids)
                {
                    if (int.TryParse(idStr, out int seatId))
                    {
                        selectedSeatIds.Add(seatId);
                    }
                }
            }

            if (selectedSeatIds.Count == 0)
            {
                TempData["ErrorMessage"] = "Vui lòng chọn ít nhất một ghế!";
                return RedirectToAction("Booking", new { id = tripId });
            }

            // Kiểm tra các ghế có sẵn không
            var seats = _context.BusSeats
                .Where(s => selectedSeatIds.Contains(s.Id) && s.BusId == trip.BusId && s.IsActive)
                .ToList();

            if (seats.Count != selectedSeatIds.Count)
            {
                TempData["ErrorMessage"] = "Một số ghế không hợp lệ!";
                return RedirectToAction("Booking", new { id = tripId });
            }

            // Kiểm tra ghế có đang available không
            var unavailableSeats = seats.Where(s => s.Status != "Available" && s.Status != "Selecting").ToList();
            if (unavailableSeats.Any())
            {
                TempData["ErrorMessage"] = $"Ghế {string.Join(", ", unavailableSeats.Select(s => s.SeatCode))} đã được đặt!";
                return RedirectToAction("Booking", new { id = tripId });
            }

            // Tính tổng tiền
            var pricePerTicket = trip.Price ?? 0;
            var totalAmount = pricePerTicket * selectedSeatIds.Count;

            // Tạo booking
            var booking = new Booking
            {
                TripId = tripId,
                UserId = user.Id,
                TicketCount = selectedSeatIds.Count,
                PricePerTicket = pricePerTicket,
                TotalAmount = totalAmount,
                Status = paymentMethod == "Online" ? "Pending" : "Confirmed", // Online chờ thanh toán, Counter đã xác nhận
                PaymentMethod = paymentMethod,
                PaymentStatus = paymentMethod == "Online" ? "Pending" : "Pending", // Cả 2 đều chưa thanh toán, admin sẽ duyệt
                BookingDate = DateTime.Now
            };

            _context.Bookings.Add(booking);
            _context.SaveChanges();

            // Tạo booking seats và cập nhật trạng thái ghế
            foreach (var seat in seats)
            {
                var bookingSeat = new BookingSeat
                {
                    BookingId = booking.Id,
                    SeatId = seat.Id,
                    SeatCode = seat.SeatCode
                };
                _context.BookingSeats.Add(bookingSeat);

                // Cập nhật trạng thái ghế thành "Sold"
                seat.Status = "Sold";
            }

            _context.SaveChanges();

            TempData["SuccessMessage"] = $"Đặt vé thành công! Mã booking: {booking.Id}";
            return RedirectToAction("BookingSuccess", new { bookingId = booking.Id });
        }

        // GET: Trips/BookingSuccess - Trang xác nhận đặt vé thành công
        public IActionResult BookingSuccess(int bookingId)
        {
            var booking = _context.Bookings
                .Include(b => b.Trip)
                    .ThenInclude(t => t.Route)
                .Include(b => b.Trip)
                    .ThenInclude(t => t.Bus)
                .Include(b => b.User)
                .Include(b => b.BookingSeats)
                    .ThenInclude(bs => bs.Seat)
                .FirstOrDefault(b => b.Id == bookingId);

            if (booking == null)
            {
                return NotFound();
            }

            return View(booking);
        }
    }
}

