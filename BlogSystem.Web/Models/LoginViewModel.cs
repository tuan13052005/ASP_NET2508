using BlogSystem.Application.DTOs.Users;
using System.ComponentModel.DataAnnotations;

namespace BlogSystem.Web.Models
{
    public class LoginViewModel
    {
        public UserLoginDTO User { get; set; } = new UserLoginDTO();
        
    }
}
