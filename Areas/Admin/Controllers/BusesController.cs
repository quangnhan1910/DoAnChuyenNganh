using Microsoft.AspNetCore.Mvc;
using QNTBus_Web.Data;
using QNTBus_Web.Models;
using Microsoft.EntityFrameworkCore;
using System.Text;
using System.Linq;
using System.Text.Json;

namespace QNTBus_Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class BusesController : AdminBaseController
    {
        private readonly ApplicationDbContext _context;

        public BusesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Admin/Buses
        public IActionResult Index()
        {
            var list = _context.Buses.ToList();
            return View(list);
        }

        // GET: Admin/Buses/Create
        public IActionResult Create()
        {
            return View(new Bus { SeatCount = 40, Status = "Hoạt động" });
        }

        // POST: Admin/Buses/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Bus model, List<IFormFile>? imageFiles, List<string>? amenities, string? SeatConfigJson)
        {
            // Kiểm tra biển số xe trùng
            if (_context.Buses.Any(x => x.PlateNumber == model.PlateNumber))
            {
                ModelState.AddModelError("PlateNumber", "Biển số xe đã tồn tại.");
            }

            // Xử lý upload nhiều hình ảnh
            var imagePaths = new List<string>();
            if (imageFiles != null && imageFiles.Any())
            {
                var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif" };
                var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", "buses");
                if (!Directory.Exists(uploadsFolder))
                {
                    Directory.CreateDirectory(uploadsFolder);
                }

                foreach (var imageFile in imageFiles)
                {
                    if (imageFile != null && imageFile.Length > 0)
                    {
                        var fileExtension = Path.GetExtension(imageFile.FileName).ToLowerInvariant();
                        
                        if (!allowedExtensions.Contains(fileExtension))
                        {
                            ModelState.AddModelError("ImagePath", $"File {imageFile.FileName} không đúng định dạng. Chỉ chấp nhận: .jpg, .jpeg, .png, .gif");
                            continue;
                        }

                        if (imageFile.Length > 5 * 1024 * 1024) // 5MB
                        {
                            ModelState.AddModelError("ImagePath", $"File {imageFile.FileName} quá lớn. Tối đa 5MB");
                            continue;
                        }

                        var uniqueFileName = $"{Guid.NewGuid()}{fileExtension}";
                        var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                        using (var fileStream = new FileStream(filePath, FileMode.Create))
                        {
                            imageFile.CopyTo(fileStream);
                        }

                        imagePaths.Add($"/images/buses/{uniqueFileName}");
                    }
                }
            }

            if (imagePaths.Any())
            {
                model.ImageList = imagePaths;
            }

            // Xử lý tiện ích (amenities)
            if (amenities != null && amenities.Any())
            {
                model.Amenities = string.Join(",", amenities);
            }

            if (ModelState.IsValid)
            {
                // Lưu xe trước
                _context.Buses.Add(model);
                _context.SaveChanges();

                // Nếu form có gửi cấu hình ghế thì lưu xuống bảng BusSeats
                if (!string.IsNullOrEmpty(SeatConfigJson))
                {
                    try
                    {
                        var seats = JsonSerializer.Deserialize<List<TempSeatDto>>(SeatConfigJson);
                        if (seats != null && seats.Any())
                        {
                            foreach (var s in seats)
                            {
                                _context.BusSeats.Add(new BusSeat
                                {
                                    BusId = model.Id,
                                    SeatCode = s.seatCode,
                                    Deck = s.deck,
                                    OrderNo = s.orderNo,
                                    Status = s.status,
                                    IsActive = true
                                });
                            }
                            _context.SaveChanges();
                        }
                    }
                    catch (Exception ex)
                    {
                        // Log lỗi nếu cần
                        ModelState.AddModelError("", "Có lỗi khi lưu cấu hình ghế: " + ex.Message);
                    }
                }

                TempData["SuccessMessage"] = "Thêm xe thành công!";
                return RedirectToAction(nameof(Index));
            }
            return View(model);
        }

        // DTO tạm để nhận JSON ghế
        public class TempSeatDto
        {
            public string seatCode { get; set; } = "";
            public string deck { get; set; } = "Duoi";
            public int orderNo { get; set; }
            public string status { get; set; } = "Available";
        }

        // GET: Admin/Buses/Details/5
        public IActionResult Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var bus = _context.Buses.Find(id);
            if (bus == null)
            {
                return NotFound();
            }

            return View(bus);
        }

        // POST: Admin/Buses/DeleteImage
        [HttpPost]
        public IActionResult DeleteImage(int busId, string imagePath)
        {
            try
            {
                var bus = _context.Buses.Find(busId);
                if (bus == null)
                {
                    return Json(new { success = false, message = "Không tìm thấy xe." });
                }

                // Xóa file vật lý từ server
                if (!string.IsNullOrEmpty(imagePath))
                {
                    var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", imagePath.TrimStart('/'));
                    if (System.IO.File.Exists(filePath))
                    {
                        System.IO.File.Delete(filePath);
                    }
                }

                // Cập nhật danh sách hình ảnh trong database
                var currentImages = bus.ImageList ?? new List<string>();
                currentImages = currentImages.Where(img => img != imagePath).ToList();

                if (currentImages.Any())
                {
                    bus.ImageList = currentImages;
                }
                else
                {
                    // Nếu không còn hình ảnh nào, xóa cả ImagePath và ImagePaths
                    bus.ImagePath = null;
                    bus.ImagePaths = null;
                }

                _context.Buses.Update(bus);
                _context.SaveChanges();

                return Json(new { success = true, message = "Xóa hình ảnh thành công." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Lỗi: {ex.Message}" });
            }
        }

        // GET: Admin/Buses/Edit/5
        public IActionResult Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var item = _context.Buses.Find(id);
            if (item == null)
            {
                return NotFound();
            }

            return View(item);
        }

        // POST: Admin/Buses/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Bus model, List<IFormFile>? imageFiles, List<string>? amenities, string? SeatConfigJson)
        {
            if (id != model.Id)
            {
                return NotFound();
            }

            // Kiểm tra biển số xe trùng với xe khác
            if (_context.Buses.Any(x => x.PlateNumber == model.PlateNumber && x.Id != id))
            {
                ModelState.AddModelError("PlateNumber", "Biển số xe đã được sử dụng bởi xe khác.");
            }

            var existingBus = _context.Buses.Find(id);
            if (existingBus == null)
            {
                return NotFound();
            }

            // Lấy danh sách hình ảnh hiện tại
            var currentImages = existingBus.ImageList ?? new List<string>();

            // Xử lý upload hình ảnh mới (thêm vào danh sách hiện có)
            if (imageFiles != null && imageFiles.Any())
            {
                var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif" };
                var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", "buses");
                if (!Directory.Exists(uploadsFolder))
                {
                    Directory.CreateDirectory(uploadsFolder);
                }

                foreach (var imageFile in imageFiles)
                {
                    if (imageFile != null && imageFile.Length > 0)
                    {
                        var fileExtension = Path.GetExtension(imageFile.FileName).ToLowerInvariant();
                        
                        if (!allowedExtensions.Contains(fileExtension))
                        {
                            ModelState.AddModelError("ImagePath", $"File {imageFile.FileName} không đúng định dạng. Chỉ chấp nhận: .jpg, .jpeg, .png, .gif");
                            continue;
                        }

                        if (imageFile.Length > 5 * 1024 * 1024) // 5MB
                        {
                            ModelState.AddModelError("ImagePath", $"File {imageFile.FileName} quá lớn. Tối đa 5MB");
                            continue;
                        }

                        var uniqueFileName = $"{Guid.NewGuid()}{fileExtension}";
                        var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                        using (var fileStream = new FileStream(filePath, FileMode.Create))
                        {
                            imageFile.CopyTo(fileStream);
                        }

                        currentImages.Add($"/images/buses/{uniqueFileName}");
                    }
                }
            }

            // Cập nhật danh sách hình ảnh
            if (currentImages.Any())
            {
                model.ImageList = currentImages;
            }
            else
            {
                // Giữ nguyên ảnh cũ nếu không có ảnh mới
                model.ImagePath = existingBus.ImagePath;
                model.ImagePaths = existingBus.ImagePaths;
            }

            // Xử lý tiện ích (amenities)
            if (amenities != null && amenities.Any())
            {
                model.Amenities = string.Join(",", amenities);
            }
            else
            {
                model.Amenities = existingBus.Amenities;
            }

            if (ModelState.IsValid)
            {
                try
                {
                    existingBus.PlateNumber = model.PlateNumber;
                    existingBus.BusType = model.BusType;
                    existingBus.SeatCount = model.SeatCount;
                    existingBus.Status = model.Status;
                    existingBus.Amenities = model.Amenities;
                    
                    // Cập nhật hình ảnh
                    if (currentImages.Any())
                    {
                        existingBus.ImageList = currentImages;
                    }
                    // Nếu không có ảnh mới, giữ nguyên ảnh cũ (không cần cập nhật)

                    _context.Buses.Update(existingBus);
                    _context.SaveChanges();

                    // Xử lý cấu hình ghế nếu có
                    if (!string.IsNullOrEmpty(SeatConfigJson))
                    {
                        try
                        {
                            // Xóa các ghế cũ của xe này
                            var oldSeats = _context.BusSeats.Where(s => s.BusId == id).ToList();
                            _context.BusSeats.RemoveRange(oldSeats);
                            _context.SaveChanges();

                            // Thêm các ghế mới
                            var seats = JsonSerializer.Deserialize<List<TempSeatDto>>(SeatConfigJson);
                            if (seats != null && seats.Any())
                            {
                                foreach (var s in seats)
                                {
                                    _context.BusSeats.Add(new BusSeat
                                    {
                                        BusId = id,
                                        SeatCode = s.seatCode,
                                        Deck = s.deck,
                                        OrderNo = s.orderNo,
                                        Status = s.status,
                                        IsActive = true
                                    });
                                }
                                _context.SaveChanges();
                            }
                        }
                        catch (Exception ex)
                        {
                            // Log lỗi nếu cần
                            ModelState.AddModelError("", "Có lỗi khi cập nhật cấu hình ghế: " + ex.Message);
                        }
                    }

                    TempData["SuccessMessage"] = "Cập nhật xe thành công!";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!BusExists(model.Id))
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

        // GET: Admin/Buses/Delete/5
        public IActionResult Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var item = _context.Buses.Find(id);
            if (item == null)
            {
                return NotFound();
            }

            return View(item);
        }

        // POST: Admin/Buses/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var item = _context.Buses.Find(id);
            if (item == null)
            {
                return NotFound();
            }

            _context.Buses.Remove(item);
            _context.SaveChanges();
            TempData["SuccessMessage"] = "Xóa xe thành công!";
            return RedirectToAction(nameof(Index));
        }

        private bool BusExists(int id)
        {
            return _context.Buses.Any(e => e.Id == id);
        }

        // API endpoint để lấy thông tin xe (dùng cho AJAX)
        [HttpGet]
        public IActionResult GetBusInfo(int id)
        {
            var bus = _context.Buses.Find(id);
            if (bus == null)
            {
                return Json(null);
            }

            return Json(new
            {
                plateNumber = bus.PlateNumber,
                busType = bus.BusType ?? "-",
                seatCount = bus.SeatCount,
                firstImage = bus.ImageList != null && bus.ImageList.Any() ? bus.ImageList.First() : (bus.ImagePath ?? "")
            });
        }

        // API endpoint để lấy danh sách ghế của xe (dùng cho AJAX khi Edit)
        [HttpGet]
        public IActionResult GetSeats(int busId)
        {
            var seats = _context.BusSeats
                .Where(s => s.BusId == busId && s.IsActive)
                .Select(s => new
                {
                    seatCode = s.SeatCode,
                    status = s.Status,
                    deck = s.Deck,
                    orderNo = s.OrderNo
                })
                .OrderBy(s => s.orderNo)
                .ToList();

            return Json(seats);
        }
    }
}

