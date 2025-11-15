using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using QNTBus_Web.Data;
using QNTBus_Web.Models;
using QNTBus_Web.Helpers;
using Microsoft.EntityFrameworkCore;
using RouteModel = QNTBus_Web.Models.Route;

namespace QNTBus_Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class RoutesController : AdminBaseController
    {
        private readonly ApplicationDbContext _context;

        public RoutesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Admin/Routes
        public IActionResult Index()
        {
            var list = _context.Routes.ToList();
            return View(list);
        }

        // GET: Admin/Routes/Create
        public IActionResult Create()
        {
            // Load danh sách tỉnh thành vào ViewBag
            var provinces = VietnamProvinces.GetProvinces();
            ViewBag.Provinces = new SelectList(provinces);
            return View();
        }

        // POST: Admin/Routes/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(RouteModel model)
        {
            if (ModelState.IsValid)
            {
                _context.Routes.Add(model);
                _context.SaveChanges();
                TempData["SuccessMessage"] = "Thêm tuyến xe thành công!";
                return RedirectToAction(nameof(Index));
            }

            // Load lại danh sách tỉnh thành nếu có lỗi validation
            var provinces = VietnamProvinces.GetProvinces();
            ViewBag.Provinces = new SelectList(provinces);
            return View(model);
        }

        // GET: Admin/Routes/Edit/5
        public IActionResult Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var item = _context.Routes.Find(id);
            if (item == null)
            {
                return NotFound();
            }

            // Load danh sách tỉnh thành vào ViewBag
            var provinces = VietnamProvinces.GetProvinces();
            ViewBag.Provinces = new SelectList(provinces);
            return View(item);
        }

        // POST: Admin/Routes/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, RouteModel model)
        {
            if (id != model.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Routes.Update(model);
                    _context.SaveChanges();
                    TempData["SuccessMessage"] = "Cập nhật tuyến xe thành công!";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!RouteExists(model.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
            }

            // Load lại danh sách tỉnh thành nếu có lỗi validation
            var provinces = VietnamProvinces.GetProvinces();
            ViewBag.Provinces = new SelectList(provinces);
            return View(model);
        }

        // GET: Admin/Routes/Delete/5
        public IActionResult Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var item = _context.Routes.Find(id);
            if (item == null)
            {
                return NotFound();
            }

            return View(item);
        }

        // POST: Admin/Routes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var item = _context.Routes.Find(id);
            if (item == null)
            {
                return NotFound();
            }

            _context.Routes.Remove(item);
            _context.SaveChanges();
            TempData["SuccessMessage"] = "Xóa tuyến xe thành công!";
            return RedirectToAction(nameof(Index));
        }

        private bool RouteExists(int id)
        {
            return _context.Routes.Any(e => e.Id == id);
        }
    }
}

