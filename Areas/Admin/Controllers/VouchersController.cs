using Microsoft.AspNetCore.Mvc;
using QNTBus_Web.Areas.Admin.Controllers;

namespace QNTBus_Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class VouchersController : AdminBaseController
    {
        public IActionResult Index()
        {
            ViewData["Title"] = "Voucher giảm giá";
            return View();
        }
    }
}

