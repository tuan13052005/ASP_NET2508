using BlogSystem.Application.Interfaces;
using BlogSystem.Web.Commons.Interfaces;
using BlogSystem.Web.Filter;
using BlogSystem.Web.Models;
using Microsoft.AspNetCore.Mvc;

namespace BlogSystem.Web.Controllers
{
    //[Authorize] // bat buoc qua dang nhap moi vao duoc
    [ServiceFilter(typeof(RequiredLoginSessionFilter))]
    public class SelectRoleController : BaseController
    {
        private readonly IUserRoleService _userRoleService;
        private readonly IRoleService _roleService;
        private readonly IAuthClaimService _claimService;
        private readonly ISessionService _sessionService;
        public SelectRoleController(IUserRoleService userRoleService, IRoleService roleService, IAuthClaimService authClaimService, ISessionService sessionService)
        {
            _userRoleService = userRoleService;
            _roleService = roleService;
            _claimService = authClaimService;
            _sessionService = sessionService;
        }
        //[Authorize(Roles = "Admin, Editor")]
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            int UserId = (int)CurrentUserId;
            var roles = await _userRoleService.GetRolesByUser(UserId);
            return View(new SelectRoleViewModel
            {
                Roles = roles
            });
        }

        [HttpPost]
        public async Task<IActionResult> Index(SelectRoleViewModel model)
        {
            if (ModelState.IsValid)
            {
                string roleName = model.SelectedRole;
                var role = await _roleService.GetRoleByName(roleName);
                if (role != null)
                {
                    await _claimService.CookieSignInAsync(HttpContext, (int)CurrentUserId, CurrentUserEmail, roleName);
                    _sessionService.SetUserSession((int)CurrentUserId, CurrentUserEmail, roleName);
                    return RedirectToAction("Index", "Dashboard");
                }
                ViewData["InvaildRoleName"] = "Role khong ton tai";
            }
            int UserId = (int)CurrentUserId;
            var roles = await _userRoleService.GetRolesByUser(UserId);
            return View(new SelectRoleViewModel
            {
                Roles = roles
            });
        }
    }
}
