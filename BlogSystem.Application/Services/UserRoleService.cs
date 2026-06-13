using BlogSystem.Application.Interfaces;
using BlogSystem.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlogSystem.Application.Services
{
    public class UserRoleService : IUserRoleService
    {
        private readonly IUserRoleRepository _roleService;

        public UserRoleService(IUserRoleRepository roleService)
        {
            _roleService = roleService;
        }

        public async Task<List<string?>>GetRolesByUser (int userId)
        {
            return await _roleService.GetRolesByUserIdAsync(userId);
        }
    }
}
