using System.ComponentModel.DataAnnotations;

namespace BlogSystem.Web.Models
{
    public class SelectRoleViewModel
    {
        [Required(ErrorMessage = "Vui long chon vai tro de su dung he thong")]
        public string SelectedRole { get; set; } = null!;
        public List<string>? Roles { get; set; }
    }
}
