using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using QNTBus_Web.Data;
using QNTBus_Web.Models;
using Microsoft.EntityFrameworkCore;

namespace QNTBus_Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class DriversController : AdminBaseController
    {
        private readonly ApplicationDbContext _context;

        public DriversController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Admin/Drivers
        public IActionResult Index()
        {
            var drivers = _context.Drivers.ToList();
            return View(drivers);
        }

        // GET: Admin/Drivers/Create
        public IActionResult Create()
        {
            return View(new Driver { Status = "Hoạt động" });
        }

        // POST: Admin/Drivers/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Driver model)
        {
            // Kiểm tra số điện thoại trùng
            if (_context.Drivers.Any(x => x.PhoneNumber == model.PhoneNumber))
            {
                ModelState.AddModelError("PhoneNumber", "Số điện thoại đã được sử dụng.");
            }

            if (ModelState.IsValid)
            {
                _context.Drivers.Add(model);
                _context.SaveChanges();
                TempData["SuccessMessage"] = "Thêm tài xế thành công!";
                return RedirectToAction(nameof(Index));
            }
            return View(model);
        }

        // GET: Admin/Drivers/Edit/5
        public IActionResult Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var driver = _context.Drivers.Find(id);
            if (driver == null)
            {
                return NotFound();
            }

            return View(driver);
        }

        // POST: Admin/Drivers/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Driver model)
        {
            if (id != model.Id)
            {
                return NotFound();
            }

            // Kiểm tra số điện thoại trùng với tài xế khác
            if (_context.Drivers.Any(x => x.PhoneNumber == model.PhoneNumber && x.Id != id))
            {
                ModelState.AddModelError("PhoneNumber", "Số điện thoại đã được sử dụng bởi tài xế khác.");
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Drivers.Update(model);
                    _context.SaveChanges();
                    TempData["SuccessMessage"] = "Cập nhật tài xế thành công!";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!DriverExists(model.Id))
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

        // GET: Admin/Drivers/Delete/5
        public IActionResult Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var driver = _context.Drivers.Find(id);
            if (driver == null)
            {
                return NotFound();
            }

            return View(driver);
        }

        // POST: Admin/Drivers/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var driver = _context.Drivers.Find(id);
            if (driver == null)
            {
                return NotFound();
            }

            // Kiểm tra xem tài xế có đang được sử dụng trong chuyến xe không
            if (_context.Trips.Any(t => t.DriverId == id))
            {
                TempData["ErrorMessage"] = "Không thể xóa tài xế này vì đang được sử dụng trong các chuyến xe.";
                return RedirectToAction(nameof(Index));
            }

            _context.Drivers.Remove(driver);
            _context.SaveChanges();
            TempData["SuccessMessage"] = "Xóa tài xế thành công!";
            return RedirectToAction(nameof(Index));
        }

        private bool DriverExists(int id)
        {
            return _context.Drivers.Any(e => e.Id == id);
        }

        // API endpoint để lấy thông tin tài xế (dùng cho AJAX)
        [HttpGet]
        public IActionResult GetDriverInfo(int id)
        {
            var driver = _context.Drivers.Find(id);
            if (driver == null)
            {
                return Json(null);
            }

            return Json(new
            {
                fullName = driver.FullName,
                phoneNumber = driver.PhoneNumber,
                address = driver.Address ?? "-"
            });
        }
    }
}

