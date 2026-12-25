using AutoMapper;
using Business.Abstract;
using DTO.DTOs.AboutDtos;
using Entity.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace OnlineEduApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AboutsController(IGenericService<About> _aboutService,IMapper _mapper) : ControllerBase
{
    [AllowAnonymous]
    [HttpGet]
   public IActionResult Get()
   {
      var values = _aboutService.TGetList();
      return Ok(values);
   }

    [AllowAnonymous]
    [HttpGet("{id}")]
   public IActionResult GetById(int id)
   {
      var value = _aboutService.TGetById(id);
      return value is null ? NotFound() : Ok(value);
   }

   [HttpDelete("{id}")]
   public IActionResult Delete(int id)
   {
      if (_aboutService.TGetById(id) is null) return NotFound();
      _aboutService.TDelete(id);
      return Ok("The About section has been deleted.");
   }

   [HttpPost]
   public IActionResult Create(CreateAboutDto createAboutDto)
   {
      var newValue=_mapper.Map<About>(createAboutDto);
      _aboutService.TCrate(newValue);
      return Ok("The About section has been created.");
   }

   [HttpPut]
   public IActionResult Update(UpdateAboutDto updateAboutDto)
   {
      var value= _mapper.Map<About>(updateAboutDto);
      _aboutService.TUpdate(value);
      return Ok("The About section has been updated.");
   }
}