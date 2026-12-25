using System.ComponentModel.DataAnnotations;

namespace DTO.DTOs.LoginDtos;

public class LoginDto
{
    [Required, EmailAddress, StringLength(256)]
    public string Email { get; set; }

    [Required, StringLength(128)]
    public string Password { get; set; }
}
