using AutoMapper;
using DTO.DTOs.BlogCategoryDtos;
using Entity.Entities;

namespace OnlineEduApi.Mapping;

public class BlogCategoryMapping:Profile
{
    public BlogCategoryMapping()
    {
        CreateMap<CreateBlogCategoryDto, BlogCategory>().ReverseMap();
        CreateMap<UpdateBlogCategoryDto, BlogCategory>().ReverseMap();
        // Blogs is left out: a blog already carries its category, so mapping it back would loop.
        CreateMap<BlogCategory, ResultBlogCategoryDto>()
            .ForMember(x => x.Blogs, o => o.Ignore());
    }
}