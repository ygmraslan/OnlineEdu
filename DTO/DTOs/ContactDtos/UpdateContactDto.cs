using System.ComponentModel.DataAnnotations;
namespace DTO.DTOs.ContactDtos;

public class UpdateContactDto
{
    public int ContactId { get; set; }
    public string MapUrl { get; set; }
    public string Address { get; set; }
    public string Phone { get; set; }
    [EmailAddress]
    public string Email { get; set; }
}