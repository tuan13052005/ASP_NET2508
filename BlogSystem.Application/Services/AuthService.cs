using BlogSystem.Application.DTOs.Users;
using BlogSystem.Application.Interfaces;
using BlogSystem.Domain.Entities;
using BlogSystem.Domain.Interfaces;

namespace BlogSystem.Application.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;
        //private readonly IPasswordHasher<User> _passwordHasher;
        public AuthService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }
        //chesk user login
        public async Task<User?> LoginUserAsync(UserLoginDTO dto)
        {
            var user = await _userRepository.GetByEmailAysns(dto.Email);
            if (user == null)
            {
                return null;
            }
            var result = user.PasswordHash.Equals(dto.Password) ? user : null;
            return result;
            //se dieu chinh khi mat khau duoc ma hoa
        }
    }
}
