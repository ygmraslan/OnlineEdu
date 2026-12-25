using System.ComponentModel.DataAnnotations;
namespace OnlineEduUI.DTOs.CourseDtos;

public class UpdateCourseDto
{
    public int CourseId { get; set; }
    public string Name { get; set; }
    public string ImageUrl { get; set; }
    [Range(1, int.MaxValue, ErrorMessage = "Please choose a category.")]
    public int CourseCategoryId { get; set; }
    [Range(0, 1000000)]
    public decimal Price { get; set; }
    public bool IsShown { get; set; }
}