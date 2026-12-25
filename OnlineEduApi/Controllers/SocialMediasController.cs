using AutoMapper;
using Business.Abstract;
using DTO.DTOs.MessageDtos;
using Entity.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace OnlineEduApi.Controllers;
[Route("api/[controller]")]
[ApiController]
public class SocialMediasController(IGenericService<SocialMedia> _socialMediaService,IMapper _mapper): ControllerBase
{
    [AllowAnonymous]
    [HttpGet]
    public IActionResult Get()
    {
        var values = _socialMediaService.TGetList();
        return Ok(values);
    }

    [AllowAnonymous]
    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        var value = _socialMediaService.TGetById(id);
        return value is null ? NotFound() : Ok(value);
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        if (_socialMediaService.TGetById(id) is null) return NotFound();
        _socialMediaService.TDelete(id);
        return Ok("The Social Media section has been deleted.");
    }

    [HttpPost]
    public IActionResult Create(CreateSocialMediaDto createSocialMediaDto)
    {
        var newValue=_mapper.Map<SocialMedia>(createSocialMediaDto);
        _socialMediaService.TCrate(newValue);
        return Ok("The Social Media section has been created.");
    }

    [HttpPut]
    public IActionResult Update(UpdateSocialMediaDto updateSocialMediaDto)
    {
        var value= _mapper.Map<SocialMedia>(updateSocialMediaDto);
        _socialMediaService.TUpdate(value);
        return Ok("The Social Media section has been updated.");
    } 
}