using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using QNTBus_Web.Data;
using QNTBus_Web.Models;
using Microsoft.EntityFrameworkCore;

namespace QNTBus_Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class BusStationsController : AdminBaseController
    {
        private readonly ApplicationDbContext _context;

        public BusStationsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Admin/BusStations
        public IActionResult Index()
        {
            var stations = _context.BusStations.ToList();
            return View(stations);
        }

        // GET: Admin/BusStations/Create
        public IActionResult Create()
        {
            return View(new BusStation { Status = "Hoạt động" });
        }

        // POST: Admin/BusStations/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(BusStation model)
        {
            if (ModelState.IsValid)
            {
                _context.BusStations.Add(model);
                _context.SaveChanges();
                TempData["SuccessMessage"] = "Thêm bến xe thành công!";
                return RedirectToAction(nameof(Index));
            }
            return View(model);
        }

        // GET: Admin/BusStations/Edit/5
        public IActionResult Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var station = _context.BusStations.Find(id);
            if (station == null)
            {
                return NotFound();
            }

            return View(station);
        }

        // POST: Admin/BusStations/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, BusStation model)
        {
            if (id != model.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.BusStations.Update(model);
                    _context.SaveChanges();
                    TempData["SuccessMessage"] = "Cập nhật bến xe thành công!";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!BusStationExists(model.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
            }
            return View(model);
        }

        // GET: Admin/BusStations/Delete/5
        public IActionResult Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var station = _context.BusStations.Find(id);
            if (station == null)
            {
                return NotFound();
            }

            return View(station);
        }

        // POST: Admin/BusStations/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var station = _context.BusStations.Find(id);
            if (station != null)
            {
                // Kiểm tra xem bến xe có đang được sử dụng trong chuyến xe không
                var isUsed = _context.Trips.Any(t => t.DepartureStationId == id || t.ArrivalStationId == id);
                if (isUsed)
                {
                    TempData["ErrorMessage"] = "Không thể xóa bến xe này vì đang được sử dụng trong các chuyến xe.";
                    return RedirectToAction(nameof(Index));
                }

                _context.BusStations.Remove(station);
                _context.SaveChanges();
                TempData["SuccessMessage"] = "Xóa bến xe thành công!";
            }
            return RedirectToAction(nameof(Index));
        }

        // API: Get Bus Station Info
        [HttpGet]
        public IActionResult GetStationInfo(int? id)
        {
            if (id == null)
            {
                return Json(null);
            }

            var station = _context.BusStations.Find(id);
            if (station == null)
            {
                return Json(null);
            }

            return Json(new
            {
                id = station.Id,
                name = station.Name,
                address = station.Address,
                arrivalName = station.ArrivalName,
                arrivalAddress = station.ArrivalAddress,
                status = station.Status
            });
        }

        private bool BusStationExists(int id)
        {
            return _context.BusStations.Any(e => e.Id == id);
        }
    }
}

