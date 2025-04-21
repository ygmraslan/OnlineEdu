using AutoMapper;
using DTO.DTOs.MessageDtos;
using Entity.Entities;

namespace OnlineEduApi.Mapping;

public class SubscriberMapping:Profile
{
    public SubscriberMapping()
    {
        CreateMap<CreateSubscriberDto,Subscriber>().ReverseMap();
        CreateMap<UpdateSubscriberDto, Subscriber>().ReverseMap();
    }
}