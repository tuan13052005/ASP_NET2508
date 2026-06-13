using Microsoft.AspNetCore.Mvc;

namespace BlogSystem.Web.Controllers
{
    public class BaseController : Controller
    {
        protected int? CurrentUserId => HttpContext.Session.GetInt32("IdUserAccount");
        protected string? CurrentUserEmail => HttpContext.Session.GetString("EmailAccount");
    }
}
