using Microsoft.AspNetCore.Mvc;

namespace QNTBus_Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class DashboardController : AdminBaseController
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}

