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
    public class UserRoleRepository : IUserRoleRepository
    {
        private readonly BlogSystemDbContext _context;
        public UserRoleRepository(BlogSystemDbContext context)
        {
            _context = context;
        }

        public async Task<List<string?>> GetRolesByUserIdAsync(int userId)
        {
            return await _context.UserRoles.Where(ur => ur.UserId == userId)
                                           .Join(_context.Roles, ur => ur.RoleId, r => r.RoleId, (ur, r) => new { r.RoleName })
                                           .Select(r => r.RoleName)
                                           .ToListAsync();
        }
    }
}
