using AutoMapper;
using Business.Abstract;
using DTO.DTOs.MessageDtos;
using Entity.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace OnlineEduApi.Controllers;
[Route("api/[controller]")]
[ApiController]
public class MessagesController(IGenericService<Message> _messageService,IMapper _mapper): ControllerBase
{
    [HttpGet]
    public IActionResult Get()
    {
        var values = _messageService.TGetList();
        return Ok(values);
    }

    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        var value = _messageService.TGetById(id);
        return value is null ? NotFound() : Ok(value);
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        if (_messageService.TGetById(id) is null) return NotFound();
        _messageService.TDelete(id);
        return Ok("The Message section has been deleted.");
    }

    [AllowAnonymous]
    [HttpPost]
    public IActionResult Create(CreateMessageDto createMessageDto)
    {
        var newValue=_mapper.Map<Message>(createMessageDto);
        _messageService.TCrate(newValue);
        return Ok("The Message section has been created.");
    }

    [HttpPut]
    public IActionResult Update(UpdateMessageDto updateMessageDto)
    {
        var value= _mapper.Map<Message>(updateMessageDto);
        _messageService.TUpdate(value);
        return Ok("The Message section has been updated.");
    } 
}