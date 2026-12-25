using AutoMapper;
using DTO.DTOs.CourseCategoryDtos;
using Entity.Entities;

namespace OnlineEduApi.Mapping;

public class CourseCategoryMapping:Profile
{
    public CourseCategoryMapping()
    {
        CreateMap<CreateCourseCategoryDto, CourseCategory>().ReverseMap();
        CreateMap<UpdateCourseCategoryDto, CourseCategory>().ReverseMap();
        // Courses is left out: a course already carries its category, so mapping it back would loop.
        CreateMap<CourseCategory, ResultCourseCategoryDto>()
            .ForMember(x => x.Courses, o => o.Ignore());
    }
}