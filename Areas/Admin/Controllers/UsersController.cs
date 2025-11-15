using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using QNTBus_Web.Data;
using QNTBus_Web.Models;
using Microsoft.EntityFrameworkCore;

namespace QNTBus_Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class UsersController : AdminBaseController
    {
        private readonly ApplicationDbContext _context;

        public UsersController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Admin/Users
        public IActionResult Index()
        {
            var users = _context.UserAccounts
                .Include(u => u.Role)
                .ToList();
            return View(users);
        }

        // GET: Admin/Users/Create
        public IActionResult Create()
        {
            ViewBag.RoleId = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(_context.Roles.ToList(), "Id", "Name");
            return View();
        }

        // POST: Admin/Users/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(UserAccount model)
        {
            // Kiểm tra số điện thoại đã tồn tại chưa
            if (_context.UserAccounts.Any(x => x.PhoneNumber == model.PhoneNumber))
            {
                ModelState.AddModelError("PhoneNumber", "Số điện thoại đã được đăng ký.");
            }

            if (ModelState.IsValid)
            {
                _context.UserAccounts.Add(model);
                _context.SaveChanges();
                TempData["SuccessMessage"] = "Tạo tài khoản thành công!";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.RoleId = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(_context.Roles.ToList(), "Id", "Name", model.RoleId);
            return View(model);
        }

        // GET: Admin/Users/Edit/5
        public IActionResult Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var user = _context.UserAccounts.Find(id);
            if (user == null)
            {
                return NotFound();
            }

            ViewBag.RoleId = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(_context.Roles.ToList(), "Id", "Name", user.RoleId);
            return View(user);
        }

        // POST: Admin/Users/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, UserAccount model)
        {
            if (id != model.Id)
            {
                return NotFound();
            }

            // Bỏ qua validation cho Password nếu để trống (không muốn đổi password)
            if (string.IsNullOrWhiteSpace(model.Password))
            {
                ModelState.Remove("Password");
            }

            // Kiểm tra số điện thoại trùng với user khác
            if (_context.UserAccounts.Any(x => x.PhoneNumber == model.PhoneNumber && x.Id != id))
            {
                ModelState.AddModelError("PhoneNumber", "Số điện thoại đã được sử dụng bởi tài khoản khác.");
            }

            if (ModelState.IsValid)
            {
                try
                {
                    var existingUser = _context.UserAccounts.Find(id);
                    if (existingUser == null)
                    {
                        return NotFound();
                    }

                    // Cập nhật các trường
                    existingUser.FullName = model.FullName;
                    existingUser.PhoneNumber = model.PhoneNumber;
                    existingUser.Email = model.Email;
                    existingUser.RoleId = model.RoleId;

                    // Chỉ cập nhật password nếu có giá trị mới
                    if (!string.IsNullOrWhiteSpace(model.Password))
                    {
                        existingUser.Password = model.Password;
                    }

                    _context.UserAccounts.Update(existingUser);
                    _context.SaveChanges();
                    TempData["SuccessMessage"] = "Cập nhật tài khoản thành công!";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!UserExists(model.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
            }

            ViewBag.RoleId = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(_context.Roles.ToList(), "Id", "Name", model.RoleId);
            return View(model);
        }

        // GET: Admin/Users/Delete/5
        public IActionResult Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var user = _context.UserAccounts
                .Include(u => u.Role)
                .FirstOrDefault(u => u.Id == id);
            
            if (user == null)
            {
                return NotFound();
            }

            return View(user);
        }

        // POST: Admin/Users/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var user = _context.UserAccounts.Find(id);
            if (user == null)
            {
                return NotFound();
            }

            _context.UserAccounts.Remove(user);
            _context.SaveChanges();
            TempData["SuccessMessage"] = "Xóa tài khoản thành công!";
            return RedirectToAction(nameof(Index));
        }

        private bool UserExists(int id)
        {
            return _context.UserAccounts.Any(e => e.Id == id);
        }
    }
}

