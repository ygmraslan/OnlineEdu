using AutoMapper;
using DTO.DTOs.ContactDtos;
using Entity.Entities;

namespace OnlineEduApi.Mapping;

public class ContactMapping:Profile
{
    public ContactMapping()
    {
        CreateMap<CreateContactDto, Contact>().ReverseMap();
        CreateMap<UpdateContactDto, Contact>().ReverseMap();
    }
}