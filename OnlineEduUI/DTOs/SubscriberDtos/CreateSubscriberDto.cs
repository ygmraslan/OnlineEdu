using System.ComponentModel.DataAnnotations;
namespace OnlineEduUI.DTOs.SubscriberDtos;

public class CreateSubscriberDto
{
    [EmailAddress]
    public string Email { get; set; }
    public bool IsActive { get; set; }
}