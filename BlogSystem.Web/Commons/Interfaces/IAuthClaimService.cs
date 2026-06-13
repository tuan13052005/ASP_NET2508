namespace BlogSystem.Web.Commons.Interfaces
{
    public interface IAuthClaimService
    {
        public Task CookieSignInAsync(HttpContext httpContext, int userId, string email, string roleName);
        public Task CookieSignOutAsync(HttpContext httpContext);
    }
}
