using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.IdentityModel.Tokens;

namespace BlogSystem.Web.Filter
{
    public class RequiredLoginSessionFilter : IActionFilter
    {
        public void OnActionExecuted(ActionExecutedContext context)
        {
            // 
        }

        public void OnActionExecuting(ActionExecutingContext context)
        {
            var session = context.HttpContext.Session;
            var userId = session.GetInt32("IdUserAccount");
            var email = session.GetString("EmailAccount");

            if (!userId.HasValue || string.IsNullOrEmpty(email))
            {
                context.Result = new RedirectToActionResult("Index", "Login", null);
            }
        }
    }
}
