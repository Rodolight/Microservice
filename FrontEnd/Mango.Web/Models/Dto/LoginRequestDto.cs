using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Mango.Web.Models.Dto;

public class LoginRequestDto
{
     [Required]
     [DisplayName("User Name")]
    public string? UserName { get; set; }

    [Required]
     public string? Password { get; set; }
}