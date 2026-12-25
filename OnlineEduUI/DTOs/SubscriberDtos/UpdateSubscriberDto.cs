using System.ComponentModel.DataAnnotations;
namespace OnlineEduUI.DTOs.SubscriberDtos;

public class UpdateSubscriberDto
{
    public int SubscriberId { get; set; }
    [EmailAddress]
    public string Email { get; set; }
    public bool IsActive { get; set; }
}