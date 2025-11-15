using Microsoft.AspNetCore.Mvc;
using QNTBus_Web.Areas.Admin.Controllers;

namespace QNTBus_Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class StatisticsController : AdminBaseController
    {
        public IActionResult Index()
        {
            ViewData["Title"] = "Thống kê doanh thu";
            return View();
        }
    }
}

