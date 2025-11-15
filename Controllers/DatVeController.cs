using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using QNTBus_Web.Data;
using QNTBus_Web.ViewModels;
using QNTBus_Web.Models;
using QNTBus_Web.Helpers;
using System.Linq;
using System;

namespace QNTBus_Web.Controllers
{
    // bắt buộc đăng nhập
    public class DatVeController : SecuredController
    {
        private readonly ApplicationDbContext _context;

        public DatVeController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /DatVe
        public IActionResult Index()
        {
            // Load danh sách tỉnh thành vào ViewBag
            var provinces = VietnamProvinces.GetProvinces();
            ViewBag.Provinces = new SelectList(provinces);

            // lấy phone từ session
            var phone = HttpContext.Session.GetString("UserPhone");

            if (!string.IsNullOrEmpty(phone))
            {
                var user = _context.UserAccounts.FirstOrDefault(x => x.PhoneNumber == phone);
                if (user != null)
                {
                    ViewBag.FullName = user.FullName;
                    ViewBag.Email = user.Email;
                    ViewBag.PhoneNumber = user.PhoneNumber;
                }
            }

            // Load tất cả các chuyến xe đang mở bán
            var trips = _context.Trips
                .Include(t => t.Route)
                .Include(t => t.Bus)
                .Include(t => t.DepartureStation)
                .Include(t => t.ArrivalStation)
                .Where(t => t.IsActive && t.Status == "MoBan")
                .OrderBy(t => t.DepartureTime)
                .ToList();

            ViewBag.Trips = trips;

            return View();
        }

        // POST: /DatVe - Tìm kiếm chuyến xe
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Index(string fromLocation, string toLocation, DateTime? travelDate)
        {
            // Redirect đến TripsController để tìm kiếm chuyến
            return RedirectToAction("Search", "Trips", new { fromLocation, toLocation, travelDate });
        }

        public IActionResult Confirm()
        {
            ViewBag.Message = TempData["BookingInfo"];
            return View();
        }

        // GET: /DatVe/Search - Redirect đến Trips/Search (không cần đăng nhập)
        [HttpGet]
        public IActionResult Search(string fromLocation, string toLocation, DateTime? travelDate)
        {
            // Redirect đến TripsController để không yêu cầu đăng nhập
            return RedirectToAction("Search", "Trips", new { fromLocation, toLocation, travelDate });
        }
    }
}
