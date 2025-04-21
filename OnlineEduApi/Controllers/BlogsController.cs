using AutoMapper;
using Business.Abstract;
using DTO.DTOs.BlogDtos;
using Entity.Entities;
using Microsoft.AspNetCore.Mvc;

namespace OnlineEduApi.Controllers;
[Route("api/[controller]")]
[ApiController]

public class BlogsController(IGenericService<Blog> _blogService,IMapper _mapper): ControllerBase
{
    [HttpGet]
    public IActionResult Get()
    {
        var values = _blogService.TGetList();
        return Ok(values);
    }

    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        var value = _blogService.TGetById(id);
        return Ok(value);
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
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