using AutoMapper;
using Business.Abstract;
using DTO.DTOs.BlogDtos;
using Entity.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace OnlineEduApi.Controllers;
[Route("api/[controller]")]
[ApiController]

public class BlogsController(IBlogService _blogService,IMapper _mapper): ControllerBase
{
    [AllowAnonymous]
    [HttpGet]
    public IActionResult Get()
    {
        var values = _mapper.Map<List<ResultBlogDto>>(_blogService.TGetBlogsWithCategories());
        return Ok(values);
    }

    [AllowAnonymous]
    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        var value = _mapper.Map<ResultBlogDto>(_blogService.TGetBlogWithCategory(id));
        return value is null ? NotFound() : Ok(value);
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        if (_blogService.TGetById(id) is null) return NotFound();
        _blogService.TDelete(id);
        return Ok("The Blog section has been deleted.");
    }

    [HttpPost]
    public IActionResult Create(CreateBlogDto createBlogDto)
    {
        var newValue=_mapper.Map<Blog>(createBlogDto);
        _blogService.TCrate(newValue);
        return Ok("The Blog section has been created.");
    }

    [HttpPut]
    public IActionResult Update(UpdateBlogDto updateBlogDto)
    {
        var value= _mapper.Map<Blog>(updateBlogDto);
        _blogService.TUpdate(value);
        return Ok("The Blog section has been updated.");
    } 
}