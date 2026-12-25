using System.ComponentModel.DataAnnotations;
namespace DTO.DTOs.MessageDtos;

public class CreateSubscriberDto
{
    [EmailAddress]
    public string Email { get; set; }
    public bool IsActive { get; set; }
}