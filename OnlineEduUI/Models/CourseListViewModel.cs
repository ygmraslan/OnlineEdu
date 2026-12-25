using OnlineEduUI.DTOs.CourseCategoryDtos;
using OnlineEduUI.DTOs.CourseDtos;

namespace OnlineEduUI.Models;

public class CourseListViewModel
{
    public List<ResultCourseCategoryDto> Categories { get; set; } = [];
    public List<ResultCourseDto> Courses { get; set; } = [];
    public int? SelectedCategoryId { get; set; }
}
