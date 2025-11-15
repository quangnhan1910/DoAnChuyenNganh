using Microsoft.AspNetCore.Mvc;

namespace QNTBus_Web.Controllers
{
    public class TuyenDungController : Controller
    {
        public IActionResult Index()
        {
            ViewData["Title"] = "Tuyển dụng";
            return View();
        }
    }
}

