namespace BlogSystem.Web.Commons.Interfaces
{
    public interface ISessionService
    {
        void SetUserSession(int userId, string email, string role);
        void ClearSession();
        int? GetUserId();
        string? GetRoleName();
    }
}
