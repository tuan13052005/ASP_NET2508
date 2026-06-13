using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlogSystem.Domain.Interfaces
{
    public interface IUserRoleRepository
    {
        Task<List<string?>> GetRolesByUserIdAsync(int userId); 

    }
}
