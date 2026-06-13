using BlogSystem.Domain.Entities;
using BlogSystem.Domain.Interfaces;
using BlogSystem.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlogSystem.Infrastructure.Repositories
{
    public class RoleRepository : IRoleRepository
    {
        private readonly BlogSystemDbContext _context;
        public RoleRepository(BlogSystemDbContext context)
        {
            _context = context;
        }
        public async Task<Role?> GetRoleByNameAsync(string roleName)
        {
            return await _context.Roles.FirstOrDefaultAsync(r => r.RoleName == roleName);
        }
    }

}
