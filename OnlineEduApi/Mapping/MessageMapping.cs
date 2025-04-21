using AutoMapper;
using DTO.DTOs.MessageDtos;
using Entity.Entities;

namespace OnlineEduApi.Mapping;

public class MessageMapping:Profile
{
    public MessageMapping()
    {
        CreateMap<CreateMessageDto, Message>().ReverseMap();
        CreateMap<UpdateMessageDto, Message>().ReverseMap();
    }
}