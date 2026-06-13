using BlogSystem.Web.Commons.Interfaces;

namespace BlogSystem.Web.Commons.Services
{
    public class SessionService : ISessionService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        public SessionService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }
        private ISession Session => _httpContextAccessor.HttpContext!.Session;
        public void ClearSession()
        {
            Session.Clear();
        }

        public string? GetRoleName()
        {
            return Session.GetString("RoleName");
        }

        public int? GetUserId()
        {
            return Session.GetInt32("IdUserAccount");
        }

        public void SetUserSession(int userId, string email, string role)
        {
            Session.SetInt32("IdUserAccount", userId);
            Session.SetString("EmailAccount", email);
            Session.SetString("RoleName", role);
        }
    }
}
