using BlogSystem.Application.DTOs.Roles;
using BlogSystem.Application.Interfaces;
using BlogSystem.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlogSystem.Application.Services
{
    public class RoleService : IRoleService
    {
        private readonly IRoleRepository _roleRepository;
        public RoleService(IRoleRepository repository)
        {
            _roleRepository = repository;
        }

        public async Task<ListRoleDTO?> GetRoleByName(string Name)
        {
            var role = await _roleRepository.GetRoleByNameAsync(Name);
            if (role == null) return null;
            return new ListRoleDTO
            {
                RoleName = role.RoleName,
                Id = role.RoleId
            };
        }
    }

}
