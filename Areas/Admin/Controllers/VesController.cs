using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QNTBus_Web.Data;
using QNTBus_Web.Models;
using System.Linq;

namespace QNTBus_Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class VesController : AdminBaseController
    {
        private readonly ApplicationDbContext _context;

        public VesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Admin/Ves
        public IActionResult Index()
        {
            var bookings = _context.Bookings
                .Include(b => b.Trip)
                    .ThenInclude(t => t.Route)
                .Include(b => b.Trip)
                    .ThenInclude(t => t.Bus)
                .Include(b => b.User)
                .Include(b => b.BookingSeats)
                .OrderByDescending(b => b.BookingDate)
                .ToList();

            return View(bookings);
        }

        // GET: Admin/Ves/Details/5
        public IActionResult Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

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
                .FirstOrDefault(b => b.Id == id);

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

        // GET: Admin/Ves/Edit/5
        public IActionResult Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var booking = _context.Bookings
                .Include(b => b.Trip)
                    .ThenInclude(t => t.Bus)
                .Include(b => b.User)
                .Include(b => b.BookingSeats)
                    .ThenInclude(bs => bs.Seat)
                .FirstOrDefault(b => b.Id == id);

            if (booking == null)
            {
                return NotFound();
            }

            // Load tất cả ghế của xe để có thể sửa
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

        // POST: Admin/Ves/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, string paymentStatus, string? notes, string? seatIds)
        {
            var booking = _context.Bookings
                .Include(b => b.Trip)
                .Include(b => b.BookingSeats)
                .FirstOrDefault(b => b.Id == id);

            if (booking == null)
            {
                return NotFound();
            }

            // Xử lý PaymentStatus
            if (!string.IsNullOrEmpty(paymentStatus))
            {
                var oldPaymentStatus = booking.PaymentStatus;
                booking.PaymentStatus = paymentStatus;

                // Logic khi chuyển sang "Đã thanh toán"
                if (paymentStatus == "Paid" && oldPaymentStatus != "Paid")
                {
                    booking.Status = "Confirmed";
                    // Đánh dấu tất cả ghế trong booking này thành "Sold"
                    foreach (var bookingSeat in booking.BookingSeats)
                    {
                        var seat = _context.BusSeats.Find(bookingSeat.SeatId);
                        if (seat != null)
                        {
                            seat.Status = "Sold";
                        }
                    }
                }
                // Logic khi chuyển sang "Hủy vé" (Cancelled)
                else if (paymentStatus == "Cancelled")
                {
                    booking.Status = "Cancelled";
                    // Trả các ghế đã chọn trong booking này về "Available"
                    foreach (var bookingSeat in booking.BookingSeats)
                    {
                        var seat = _context.BusSeats.Find(bookingSeat.SeatId);
                        if (seat != null)
                        {
                            seat.Status = "Available";
                        }
                    }
                }
                // Logic khi chuyển về "Chưa thanh toán"
                else if (paymentStatus == "Pending" && oldPaymentStatus == "Paid")
                {
                    // Giữ nguyên Status, nhưng có thể cần xử lý thêm
                    booking.Status = "Pending";
                }
            }

            if (notes != null)
            {
                booking.Notes = notes;
            }

            // Xử lý sửa ghế nếu có (chỉ khi không bị hủy)
            if (!string.IsNullOrEmpty(seatIds) && booking.PaymentStatus != "Cancelled" && booking.Trip != null)
            {
                var newSeatIds = seatIds.Split(',', StringSplitOptions.RemoveEmptyEntries)
                    .Select(s => int.TryParse(s, out int seatId) ? seatId : 0)
                    .Where(seatId => seatId > 0)
                    .ToList();

                if (newSeatIds.Any())
                {
                    // Xóa các ghế cũ (trả lại trạng thái Available)
                    foreach (var oldBookingSeat in booking.BookingSeats.ToList())
                    {
                        var oldSeat = _context.BusSeats.Find(oldBookingSeat.SeatId);
                        if (oldSeat != null && oldSeat.Status == "Sold")
                        {
                            oldSeat.Status = "Available";
                        }
                        _context.BookingSeats.Remove(oldBookingSeat);
                    }

                    // Thêm các ghế mới
                    var seats = _context.BusSeats
                        .Where(s => newSeatIds.Contains(s.Id) && s.BusId == booking.Trip.BusId && s.IsActive)
                        .ToList();

                    foreach (var seat in seats)
                    {
                        if (seat.Status == "Available" || seat.Status == "Selecting")
                        {
                            var bookingSeat = new BookingSeat
                            {
                                BookingId = booking.Id,
                                SeatId = seat.Id,
                                SeatCode = seat.SeatCode
                            };
                            _context.BookingSeats.Add(bookingSeat);
                            // Nếu đã thanh toán thì đánh dấu Sold, nếu chưa thì giữ nguyên
                            if (booking.PaymentStatus == "Paid")
                            {
                                seat.Status = "Sold";
                            }
                        }
                    }

                    // Cập nhật số lượng vé và tổng tiền
                    booking.TicketCount = seats.Count;
                    booking.TotalAmount = booking.PricePerTicket * seats.Count;
                }
            }

            _context.SaveChanges();
            TempData["SuccessMessage"] = "Cập nhật booking thành công!";
            return RedirectToAction(nameof(Details), new { id });
        }

        // POST: Admin/Ves/Cancel/5 - Hủy vé
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Cancel(int id)
        {
            var booking = _context.Bookings
                .Include(b => b.BookingSeats)
                .FirstOrDefault(b => b.Id == id);

            if (booking == null)
            {
                return NotFound();
            }

            // Cập nhật trạng thái booking
            booking.Status = "Cancelled";
            booking.PaymentStatus = "Cancelled";

            // Trả các ghế đã chọn trong booking này về "Available"
            foreach (var bookingSeat in booking.BookingSeats)
            {
                var seat = _context.BusSeats.Find(bookingSeat.SeatId);
                if (seat != null)
                {
                    seat.Status = "Available";
                }
            }

            _context.SaveChanges();
            TempData["SuccessMessage"] = "Hủy vé thành công!";
            return RedirectToAction(nameof(Details), new { id });
        }

        // POST: Admin/Ves/Delete/5 - Xóa booking
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            var booking = _context.Bookings
                .Include(b => b.BookingSeats)
                .FirstOrDefault(b => b.Id == id);

            if (booking == null)
            {
                return NotFound();
            }

            // Cập nhật trạng thái ghế về Available trước khi xóa
            foreach (var bookingSeat in booking.BookingSeats)
            {
                var seat = _context.BusSeats.Find(bookingSeat.SeatId);
                if (seat != null)
                {
                    seat.Status = "Available";
                }
            }

            // Xóa các BookingSeat trước
            _context.BookingSeats.RemoveRange(booking.BookingSeats);

            // Xóa booking
            _context.Bookings.Remove(booking);
            _context.SaveChanges();

            TempData["SuccessMessage"] = "Xóa booking thành công!";
            return RedirectToAction(nameof(Index));
        }
    }
}
