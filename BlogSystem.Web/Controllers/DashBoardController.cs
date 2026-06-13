using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BlogSystem.Web.Controllers
{
    [Authorize]
    // login moi su dung duoc
    public class DashBoardController : Controller
    {
        [Authorize(Roles = "Admin, Guest")]
        public IActionResult Index()
        {
            return View();
        }
    }
}
