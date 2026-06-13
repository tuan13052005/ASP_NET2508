using Microsoft.AspNetCore.Mvc;

namespace BlogSystem.Web.Controllers
{
    public class AuthController : Controller
    {
        public IActionResult Accessdenied()
        {
            return View();
        }
    }
}
