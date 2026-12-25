using System.ComponentModel.DataAnnotations;
namespace OnlineEduUI.DTOs.MessageDtos;

public class UpdateMessageDto
{
    public int MessageId { get; set; }
    [StringLength(100)]
    public string Name { get; set; }
    [EmailAddress]
    public string Email { get; set; }
    [StringLength(150)]
    public string Subject { get; set; }
    [StringLength(2000)]
    public string Content { get; set; }
}