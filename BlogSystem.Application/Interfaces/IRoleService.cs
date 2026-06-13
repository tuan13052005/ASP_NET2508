using BlogSystem.Application.DTOs.Roles;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlogSystem.Application.Interfaces
{
    public interface IRoleService
    {
        Task<ListRoleDTO?> GetRoleByName(string Name);
    }
}
