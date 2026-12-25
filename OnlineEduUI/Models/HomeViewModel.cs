using OnlineEduUI.DTOs.AboutDtos;
using OnlineEduUI.DTOs.BannerDtos;
using OnlineEduUI.DTOs.BlogDtos;
using OnlineEduUI.DTOs.CourseCategoryDtos;
using OnlineEduUI.DTOs.CourseDtos;
using OnlineEduUI.DTOs.TestimonialDtos;

namespace OnlineEduUI.Models;

public class HomeViewModel
{
    public List<ResultBannerDto> Banners { get; set; } = [];
    public ResultAboutDto? About { get; set; }
    public List<ResultCourseCategoryDto> Categories { get; set; } = [];
    public List<ResultCourseDto> Courses { get; set; } = [];
    public List<ResultTestimonialDto> Testimonials { get; set; } = [];
    public List<ResultBlogDto> Blogs { get; set; } = [];
}
