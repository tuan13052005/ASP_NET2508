using BlogSystem.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlogSystem.Domain.Interfaces
{
    public interface IUserRepository
    {
        Task<User?> GetByEmailAysns(string email);
        Task<User?> GetByIdAysns(int id);
    }
}
