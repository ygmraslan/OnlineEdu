using AutoMapper;
using Business.Abstract;
using DTO.DTOs.ContactDtos;
using Entity.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace OnlineEduApi.Controllers;
[Route("api/[controller]")]
[ApiController]
public class ContactsController(IGenericService<Contact> _contactService,IMapper _mapper): ControllerBase
{
    [AllowAnonymous]
    [HttpGet]
    public IActionResult Get()
    {
        var values = _contactService.TGetList();
        return Ok(values);
    }

    [AllowAnonymous]
    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        var value = _contactService.TGetById(id);
        return value is null ? NotFound() : Ok(value);
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        if (_contactService.TGetById(id) is null) return NotFound();
        _contactService.TDelete(id);
        return Ok("The Contact section has been deleted.");
    }

    [HttpPost]
    public IActionResult Create(CreateContactDto createContactDto)
    {
        var newValue=_mapper.Map<Contact>(createContactDto);
        _contactService.TCrate(newValue);
        return Ok("The Contact section has been created.");
    }

    [HttpPut]
    public IActionResult Update(UpdateContactDto updateContactDto)
    {
        var value= _mapper.Map<Contact>(updateContactDto);
        _contactService.TUpdate(value);
        return Ok("The Contact section has been updated.");
    }  
}