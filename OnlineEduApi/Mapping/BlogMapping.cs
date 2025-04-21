using AutoMapper;
using DTO.DTOs.BlogCategoryDtos;
using DTO.DTOs.BlogDtos;
using Entity.Entities;

namespace OnlineEduApi.Mapping;

public class BlogMapping:Profile
{
    public BlogMapping()
    {
        CreateMap<CreateBlogDto, Blog>().ReverseMap();
        CreateMap<UpdateBlogDto, Blog>().ReverseMap();
        CreateMap<ResultBlogDto, Blog>().ReverseMap();
    }
}