using System.ComponentModel.DataAnnotations;

namespace MyMvcApp.Models;

public class LoginViewModel
{
    [Required]
    [Display(Name = "Admin Name")]
    public string AdminName { get; set; } = string.Empty;

    [Required]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;
}
