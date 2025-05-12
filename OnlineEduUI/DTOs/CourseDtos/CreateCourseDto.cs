namespace OnlineEduUI.DTOs.CourseDtos;

public class CreateCourseDto
{
    public string Name { get; set; }
    public string ImageUrl { get; set; }
    public int CourseCategoryId { get; set; }
    public decimal Price { get; set; }
    public bool IsShown { get; set; }
}