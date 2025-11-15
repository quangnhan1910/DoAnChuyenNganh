using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace QNTBus_Web.Controllers
{
    public class SecuredController : Controller
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var name = HttpContext.Session.GetString("UserName");
            if (string.IsNullOrEmpty(name))
            {
                context.Result = RedirectToAction("Login", "Account");
                return;
            }
            base.OnActionExecuting(context);
        }
    }
}
