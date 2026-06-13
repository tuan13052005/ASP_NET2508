using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlogSystem.Application.Interfaces
{
    public interface IUserRoleService
    {
        Task<List<string?>> GetRolesByUser(int userId);
    }
}
