using BlogSystem.Application.DTOs.Users;
using BlogSystem.Domain.Entities;

namespace BlogSystem.Application.Interfaces
{
    public interface IAuthService
    {
        public Task<User?> LoginUserAsync(UserLoginDTO dto);
    }
}
