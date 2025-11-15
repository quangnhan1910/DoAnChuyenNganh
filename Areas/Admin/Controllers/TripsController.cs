using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using QNTBus_Web.Data;
using QNTBus_Web.Models;
using Microsoft.EntityFrameworkCore;

namespace QNTBus_Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class TripsController : AdminBaseController
    {
        private readonly ApplicationDbContext _context;

        public TripsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Admin/Trips
        public IActionResult Index()
        {
            var trips = _context.Trips
                .Include(t => t.Route)
                .Include(t => t.Bus)
                .ToList();
            return View(trips);
        }

        // GET: Admin/Trips/Create
        public IActionResult Create()
        {
            var routes = _context.Routes
                .Select(r => new { r.Id, DisplayName = r.FromLocation + " → " + r.ToLocation }).ToList();
            ViewBag.RouteId = new SelectList(routes, "Id", "DisplayName");
            ViewBag.BusId = new SelectList(_context.Buses.Where(b => b.Status == "Hoạt động").ToList(), "Id", "PlateNumber");
            
            // Load danh sách tài xế đang hoạt động
            var drivers = _context.Drivers
                .Where(d => d.Status == "Hoạt động")
                .Select(d => new { d.Id, DisplayName = d.FullName + " - " + d.PhoneNumber })
                .ToList();
            ViewBag.DriverId = new SelectList(drivers, "Id", "DisplayName");
            ViewBag.AssistantId = new SelectList(drivers, "Id", "DisplayName");
            
            // Load danh sách bến xe đang hoạt động
            var stations = _context.BusStations
                .Where(s => s.Status == "Hoạt động")
                .Select(s => new { s.Id, DisplayName = s.Name + " → " + (s.ArrivalName ?? "-") })
                .ToList();
            ViewBag.DepartureStationId = new SelectList(stations, "Id", "DisplayName");
            ViewBag.ArrivalStationId = new SelectList(stations, "Id", "DisplayName");
            
            var defaultTrip = new Trip 
            { 
                DepartureTime = DateTime.Today.AddDays(1).AddHours(8), // Ngày mai 8:00 AM
                Status = "MoBan", // Mặc định là "Mở bán"
                IsActive = true // Mặc định là đang hoạt động
            };
            return View(defaultTrip);
        }

        // POST: Admin/Trips/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Trip model, DateTime? departureDate, TimeSpan? departureTime, DateTime? arrivalDate, TimeSpan? arrivalTime)
        {
            // Combine date và time từ form cho DepartureTime
            if (departureDate.HasValue && departureTime.HasValue)
            {
                model.DepartureTime = departureDate.Value.Date.Add(departureTime.Value);
            }

            // Combine date và time từ form cho ArrivalTime
            if (arrivalDate.HasValue && arrivalTime.HasValue)
            {
                // Nếu có cả ngày đến và giờ đến, dùng ngày đến
                model.ArrivalTime = arrivalDate.Value.Date.Add(arrivalTime.Value);
            }
            else if (arrivalDate.HasValue)
            {
                // Nếu chỉ có ngày đến, dùng ngày đến với giờ mặc định (00:00)
                model.ArrivalTime = arrivalDate.Value.Date;
            }
            else if (departureDate.HasValue && arrivalTime.HasValue)
            {
                // Nếu chỉ có giờ đến (không có ngày đến), dùng ngày đi
                model.ArrivalTime = departureDate.Value.Date.Add(arrivalTime.Value);
            }

            // Đảm bảo Status có giá trị mặc định
            if (string.IsNullOrEmpty(model.Status))
            {
                model.Status = "MoBan";
            }

            if (ModelState.IsValid)
            {
                _context.Trips.Add(model);
                _context.SaveChanges();
                TempData["SuccessMessage"] = "Thêm chuyến xe thành công!";
                return RedirectToAction(nameof(Index));
            }

            var routes = _context.Routes
                .Select(r => new { r.Id, DisplayName = r.FromLocation + " → " + r.ToLocation }).ToList();
            ViewBag.RouteId = new SelectList(routes, "Id", "DisplayName", model.RouteId);
            ViewBag.BusId = new SelectList(_context.Buses.Where(b => b.Status == "Hoạt động").ToList(), "Id", "PlateNumber", model.BusId);
            
            // Load danh sách tài xế đang hoạt động
            var drivers = _context.Drivers
                .Where(d => d.Status == "Hoạt động")
                .Select(d => new { d.Id, DisplayName = d.FullName + " - " + d.PhoneNumber })
                .ToList();
            ViewBag.DriverId = new SelectList(drivers, "Id", "DisplayName", model.DriverId);
            ViewBag.AssistantId = new SelectList(drivers, "Id", "DisplayName", model.AssistantId);
            
            // Load danh sách bến xe đang hoạt động
            var stations = _context.BusStations
                .Where(s => s.Status == "Hoạt động")
                .Select(s => new { s.Id, DisplayName = s.Name + " → " + (s.ArrivalName ?? "-") })
                .ToList();
            ViewBag.DepartureStationId = new SelectList(stations, "Id", "DisplayName", model.DepartureStationId);
            ViewBag.ArrivalStationId = new SelectList(stations, "Id", "DisplayName", model.ArrivalStationId);
            
            return View(model);
        }

        // GET: Admin/Trips/Edit/5
        public IActionResult Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var trip = _context.Trips.Find(id);
            if (trip == null)
            {
                return NotFound();
            }

            var routes = _context.Routes
                .Select(r => new { r.Id, DisplayName = r.FromLocation + " → " + r.ToLocation }).ToList();
            ViewBag.RouteId = new SelectList(routes, "Id", "DisplayName", trip.RouteId);
            ViewBag.BusId = new SelectList(_context.Buses.Where(b => b.Status == "Hoạt động").ToList(), "Id", "PlateNumber", trip.BusId);
            
            // Load danh sách tài xế đang hoạt động
            var drivers = _context.Drivers
                .Where(d => d.Status == "Hoạt động")
                .Select(d => new { d.Id, DisplayName = d.FullName + " - " + d.PhoneNumber })
                .ToList();
            ViewBag.DriverId = new SelectList(drivers, "Id", "DisplayName", trip.DriverId);
            ViewBag.AssistantId = new SelectList(drivers, "Id", "DisplayName", trip.AssistantId);
            
            // Load danh sách bến xe đang hoạt động
            var stations = _context.BusStations
                .Where(s => s.Status == "Hoạt động")
                .Select(s => new { s.Id, DisplayName = s.Name + " → " + (s.ArrivalName ?? "-") })
                .ToList();
            ViewBag.DepartureStationId = new SelectList(stations, "Id", "DisplayName", trip.DepartureStationId);
            ViewBag.ArrivalStationId = new SelectList(stations, "Id", "DisplayName", trip.ArrivalStationId);
            
            return View(trip);
        }

        // POST: Admin/Trips/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Trip model, DateTime? departureDate, TimeSpan? departureTime, DateTime? arrivalDate, TimeSpan? arrivalTime)
        {
            if (id != model.Id)
            {
                return NotFound();
            }

            // Combine date và time từ form cho DepartureTime
            if (departureDate.HasValue && departureTime.HasValue)
            {
                model.DepartureTime = departureDate.Value.Date.Add(departureTime.Value);
            }

            // Combine date và time từ form cho ArrivalTime
            if (arrivalDate.HasValue && arrivalTime.HasValue)
            {
                // Nếu có cả ngày đến và giờ đến, dùng ngày đến
                model.ArrivalTime = arrivalDate.Value.Date.Add(arrivalTime.Value);
            }
            else if (arrivalDate.HasValue)
            {
                // Nếu chỉ có ngày đến, dùng ngày đến với giờ mặc định (00:00)
                model.ArrivalTime = arrivalDate.Value.Date;
            }
            else if (departureDate.HasValue && arrivalTime.HasValue)
            {
                // Nếu chỉ có giờ đến (không có ngày đến), dùng ngày đi
                model.ArrivalTime = departureDate.Value.Date.Add(arrivalTime.Value);
            }
            else if (arrivalTime.HasValue && model.DepartureTime != default(DateTime))
            {
                // Nếu chỉ có giờ đến và đã có DepartureTime, dùng ngày đi
                model.ArrivalTime = model.DepartureTime.Date.Add(arrivalTime.Value);
            }

            // Đảm bảo Status có giá trị mặc định
            if (string.IsNullOrEmpty(model.Status))
            {
                model.Status = "MoBan";
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Trips.Update(model);
                    _context.SaveChanges();
                    TempData["SuccessMessage"] = "Cập nhật chuyến xe thành công!";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!TripExists(model.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
            }

            var routes = _context.Routes
                .Select(r => new { r.Id, DisplayName = r.FromLocation + " → " + r.ToLocation }).ToList();
            ViewBag.RouteId = new SelectList(routes, "Id", "DisplayName", model.RouteId);
            ViewBag.BusId = new SelectList(_context.Buses.Where(b => b.Status == "Hoạt động").ToList(), "Id", "PlateNumber", model.BusId);
            
            // Load danh sách tài xế đang hoạt động
            var drivers = _context.Drivers
                .Where(d => d.Status == "Hoạt động")
                .Select(d => new { d.Id, DisplayName = d.FullName + " - " + d.PhoneNumber })
                .ToList();
            ViewBag.DriverId = new SelectList(drivers, "Id", "DisplayName", model.DriverId);
            ViewBag.AssistantId = new SelectList(drivers, "Id", "DisplayName", model.AssistantId);
            
            // Load danh sách bến xe đang hoạt động
            var stations = _context.BusStations
                .Where(s => s.Status == "Hoạt động")
                .Select(s => new { s.Id, DisplayName = s.Name + " → " + (s.ArrivalName ?? "-") })
                .ToList();
            ViewBag.DepartureStationId = new SelectList(stations, "Id", "DisplayName", model.DepartureStationId);
            ViewBag.ArrivalStationId = new SelectList(stations, "Id", "DisplayName", model.ArrivalStationId);
            
            return View(model);
        }

        // GET: Admin/Trips/Details/5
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

            if (trip == null)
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

            return View(trip);
        }

        // GET: Admin/Trips/Delete/5
        public IActionResult Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var trip = _context.Trips
                .Include(t => t.Route)
                .Include(t => t.Bus)
                .FirstOrDefault(t => t.Id == id);

            if (trip == null)
            {
                return NotFound();
            }

            return View(trip);
        }

        // POST: Admin/Trips/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var trip = _context.Trips.Find(id);
            if (trip == null)
            {
                return NotFound();
            }

            _context.Trips.Remove(trip);
            _context.SaveChanges();
            TempData["SuccessMessage"] = "Xóa chuyến xe thành công!";
            return RedirectToAction(nameof(Index));
        }

        private bool TripExists(int id)
        {
            return _context.Trips.Any(e => e.Id == id);
        }
    }
}

