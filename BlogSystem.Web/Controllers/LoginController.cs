using BlogSystem.Application.Interfaces;
using BlogSystem.Web.Commons.Interfaces;
using BlogSystem.Web.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;

namespace BlogSystem.Web.Controllers
{
    public class LoginController : Controller
    {
        private readonly IAuthService _authService;
        private readonly IUserRoleService _roleService;
        private readonly IAuthClaimService _authClaimService;
        private readonly ISessionService _sessionService;
        public LoginController(IAuthService authService, IUserRoleService roleService, IAuthClaimService authClaimService, ISessionService sessionService)
        {
            _authService = authService;
            _roleService = roleService;
            _authClaimService = authClaimService;
            _sessionService = sessionService;
        }
        public IActionResult Index()
        {
            return View();
        }

        public string Test(int id, string name)
        {
            return id + name;
        }
        //login/test?id=10&name=zhangsan

        [HttpPost]
        public async Task<IActionResult> index(LoginViewModel model)
        {
            if (ModelState.IsValid)
            {
                var dto = model.User;
                var user = await _authService.LoginUserAsync(dto);
                if (user != null)
                {
                    //return RedirectToAction("Index", "Dashboard");
                    //select role neu chi co 1 role thi vao thang darkboard
                    var roles = await _roleService.GetRolesByUser(user.UserId);
                    if (roles != null && roles.Count == 1)
                    {
                        await _authClaimService.CookieSignInAsync(HttpContext, user.UserId, user.Email, roles[0]);
                        _sessionService.SetUserSession(user.UserId, user.Email, roles[0]);
                        return RedirectToAction("Index", "Dashboard");
                    }
                    // chuyen sang man hinh chon role
                    _sessionService.SetUserSession(user.UserId, user.Email, "");
                    return RedirectToAction("Index", "SelectRole");
                }
                ViewData["AccountInvalid"] = "Your account invalid";
            }
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            //remove cookie
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            foreach (var cookie in Request.Cookies.Keys)
            {
                Response.Cookies.Delete(cookie);
            };
            //remove session khi login
            HttpContext.Session.Remove("ActiveRole");
            HttpContext.Session.Remove("EmailAccount");
            HttpContext.Session.Remove("IdUserAccount");
            // xoa cache sau logout
            Response.Headers["Cache-Control"] = "no-cache, no-store, must-revalidate";
            Response.Headers["Pragma"] = "no-cache";
            Response.Headers["Expires"] = "0";
            return RedirectToAction("Index", "Login");
        }
    }
}
