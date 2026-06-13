using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlogSystem.Application.DTOs.Users
{
    public class UserLoginDTO
    {
        [Required(ErrorMessage = "Email can not emty")]
        public string Email { get; set; } = null!;

        [Required(ErrorMessage = "Password can not emty")]
        public string Password { get; set; } = null!;
    }
}
