using AutoMapper;
using DTO.DTOs.BannerDtos;
using Entity.Entities;

namespace OnlineEduApi.Mapping;

public class BannerMapping : Profile
{
    public BannerMapping()
    {
        CreateMap<CreateBannerDto, Banner>().ReverseMap();
        CreateMap<UpdateBannerDto, Banner>().ReverseMap();
    }
}