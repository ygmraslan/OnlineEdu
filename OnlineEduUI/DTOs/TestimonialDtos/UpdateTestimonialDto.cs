using System.ComponentModel.DataAnnotations;
namespace OnlineEduUI.DTOs.TestimonialDtos;

public class UpdateTestimonialDto
{
    public int TestimonialId { get; set; }
    public string Name { get; set; }
    public string Tittle { get; set; }
    public string ImageUrl { get; set; }
    public string Comment { get; set; }
    [Range(1, 5)]
    public int Star { get; set; }
}