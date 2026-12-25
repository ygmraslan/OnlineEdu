using System.ComponentModel.DataAnnotations;
namespace DTO.DTOs.MessageDtos;

public class UpdateSubscriberDto
{
    public int SubscriberId { get; set; }
    [EmailAddress]
    public string Email { get; set; }
    public bool IsActive { get; set; }
}