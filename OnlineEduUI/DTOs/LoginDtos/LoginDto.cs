using System.ComponentModel.DataAnnotations;

namespace OnlineEduUI.DTOs.LoginDtos;

public class LoginDto
{
    [Required, EmailAddress, StringLength(256)]
    public string Email { get; set; }

    [Required, StringLength(128)]
    [DataType(DataType.Password)]
    public string Password { get; set; }
}
