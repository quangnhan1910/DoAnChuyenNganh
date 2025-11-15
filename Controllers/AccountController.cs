using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using QNTBus_Web.Data;
using QNTBus_Web.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace QNTBus_Web.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AccountController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /Account/Register
        public IActionResult Register()
        {
            // Load danh sách Roles để hiển thị trong dropdown
            ViewBag.RoleId = new SelectList(_context.Roles.ToList(), "Id", "Name");
            return View();
        }

        // POST: /Account/Register
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Register(UserAccount model, string confirmPassword)
        {
            if (model.Password != confirmPassword)
            {
                ModelState.AddModelError("", "Mật khẩu xác nhận không khớp.");
            }

            if (_context.UserAccounts.Any(x => x.PhoneNumber == model.PhoneNumber))
            {
                ModelState.AddModelError("", "Số điện thoại đã được đăng ký.");
            }

            // Nếu không chọn RoleId, mặc định gán User
            if (model.RoleId == 0)
            {
                var userRole = _context.Roles.FirstOrDefault(r => r.Name == "User");
                if (userRole != null)
                {
                    model.RoleId = userRole.Id;
                }
            }

            if (ModelState.IsValid)
            {
                _context.UserAccounts.Add(model);
                _context.SaveChanges();
                return RedirectToAction("Login");
            }

            // Load lại Roles nếu có lỗi validation
            ViewBag.RoleId = new SelectList(_context.Roles.ToList(), "Id", "Name", model.RoleId);
            return View(model);
        }

        // GET: /Account/Login
        public IActionResult Login()
        {
            return View();
        }

        // POST: /Account/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Login(string phoneNumber, string password)
        {
            var user = _context.UserAccounts
                .Include(u => u.Role)
                .FirstOrDefault(x => x.PhoneNumber == phoneNumber && x.Password == password);

            if (user == null)
            {
                ModelState.AddModelError("", "Sai số điện thoại hoặc mật khẩu.");
                return View();
            }

            HttpContext.Session.SetString("UserName", user.FullName);
            HttpContext.Session.SetString("UserRole", user.Role?.Name ?? "");
            HttpContext.Session.SetString("UserPhone", user.PhoneNumber);

            return RedirectToAction("Index", "Home");
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}
