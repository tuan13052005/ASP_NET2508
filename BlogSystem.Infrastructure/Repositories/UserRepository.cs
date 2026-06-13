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
    public class UserRepository : IUserRepository
    {
        private readonly BlogSystemDbContext _context;
        public UserRepository(BlogSystemDbContext context)
        {
            _context = context;
        }
        public Task<User?> GetByEmailAysns(string email)
        {
            return _context.Users.FirstOrDefaultAsync(u => u.Email == email);
        }

        public Task<User?> GetByIdAysns(int id)
        {
            return _context.Users.FindAsync().AsTask();
        }
    }
}
