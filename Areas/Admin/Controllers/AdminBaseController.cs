using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace QNTBus_Web.Areas.Admin.Controllers
{
    public class AdminBaseController : Controller
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var role = HttpContext.Session.GetString("UserRole");
            
            // Chỉ Admin hoặc Manager mới được vào
            if (string.IsNullOrEmpty(role) || (role != "Admin" && role != "Manager"))
            {
                // Redirect về trang login ở root (không phải Admin area)
                context.Result = new RedirectResult("/Account/Login");
                return;
            }
            
            base.OnActionExecuting(context);
        }
    }
}

