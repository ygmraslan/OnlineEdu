using AutoMapper;
using Business.Abstract;
using DTO.DTOs.BannerDtos;
using Entity.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace OnlineEduApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class BannersController(IGenericService<Banner> _bannerService,IMapper _mapper):ControllerBase
{
    [AllowAnonymous]
    [HttpGet]
    public IActionResult Get()
    {
        var values = _bannerService.TGetList();
        return Ok(values);
    }

    [AllowAnonymous]
    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        var value = _bannerService.TGetById(id);
        return value is null ? NotFound() : Ok(value);
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        if (_bannerService.TGetById(id) is null) return NotFound();
        _bannerService.TDelete(id);
        return Ok("The Banner section has been deleted.");
    }

    [HttpPost]
    public IActionResult Create(CreateBannerDto createBannerDto)
    {
        var newValue=_mapper.Map<Banner>(createBannerDto);
        _bannerService.TCrate(newValue);
        return Ok("The Banner section has been created.");
    }

    [HttpPut]
    public IActionResult Update(UpdateBannerDto updateBannerDto)
    {
        var value= _mapper.Map<Banner>(updateBannerDto);
        _bannerService.TUpdate(value);
        return Ok("The Banner section has been updated.");
    }
}