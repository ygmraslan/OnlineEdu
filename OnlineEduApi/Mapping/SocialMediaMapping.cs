using AutoMapper;
using DTO.DTOs.MessageDtos;
using Entity.Entities;

namespace OnlineEduApi.Mapping;

public class SocialMediaMapping:Profile
{
    public SocialMediaMapping()
    {
        CreateMap<CreateSocialMediaDto, SocialMedia>().ReverseMap();
        CreateMap<UpdateSocialMediaDto, SocialMedia>().ReverseMap();
    }
}