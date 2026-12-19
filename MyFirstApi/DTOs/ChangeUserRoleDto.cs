//it recieves the new role from the req body
using System.ComponentModel.DataAnnotations;
using System.Drawing;
namespace MyFirstApi.DTOs;

public class ChangeUserRoleDto
{
    [Required(ErrorMessage = "Role is Required")]
    public string Role { get; set; } = string.Empty;
}
