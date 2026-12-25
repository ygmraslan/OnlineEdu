using Business.Abstract;
using DTO.DTOs.StatisticDtos;
using Entity.Entities;
using Microsoft.AspNetCore.Mvc;

namespace OnlineEduApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class StatisticsController(
    ICourseService _courseService,
    IBlogService _blogService,
    IGenericService<CourseCategory> _courseCategoryService,
    IGenericService<Message> _messageService,
    IGenericService<Subscriber> _subscriberService,
    IGenericService<Testimonial> _testimonialService) : ControllerBase
{
    [HttpGet]
    public IActionResult Get()
    {
        var values = new ResultStatisticDto
        {
            CourseCount = _courseService.TCount(),
            ShownCourseCount = _courseService.TFilteredCount(x => x.IsShown),
            CourseCategoryCount = _courseCategoryService.TCount(),
            BlogCount = _blogService.TCount(),
            MessageCount = _messageService.TCount(),
            ActiveSubscriberCount = _subscriberService.TFilteredCount(x => x.IsActive),
            TestimonialCount = _testimonialService.TCount()
        };
        return Ok(values);
    }
}
