using AutoMapper;
using Business.Abstract;
using DTO.DTOs.BlogCategoryDtos;
using Entity.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace OnlineEduApi.Controllers;
[Route("api/[controller]")]
[ApiController]
public class BlogCatagoriesController(IGenericService<BlogCategory> _blogCategoryService,IMapper _mapper, IBlogService _blogService): ControllerBase
{
    [AllowAnonymous]
    [HttpGet]
    public IActionResult Get()
    {
        var values = _blogCategoryService.TGetList();
        return Ok(values);
    }

    [AllowAnonymous]
    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        var value = _blogCategoryService.TGetById(id);
        return value is null ? NotFound() : Ok(value);
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        if (_blogCategoryService.TGetById(id) is null) return NotFound();
        if (_blogService.TFilteredCount(x => x.BlogCategoryId == id) > 0)
            return Conflict("This category still has blogs. Move or delete them first.");
        _blogCategoryService.TDelete(id);
        return Ok("The Blog Category section has been deleted.");
    }

    [HttpPost]
    public IActionResult Create(CreateBlogCategoryDto createBlogCategoryDto)
    {
        var newValue=_mapper.Map<BlogCategory>(createBlogCategoryDto);
        _blogCategoryService.TCrate(newValue);
        return Ok("The Blog Category section has been created.");
    }

    [HttpPut]
    public IActionResult Update(UpdateBlogCategoryDto updateBlogCategoryDto)
    {
        var value= _mapper.Map<BlogCategory>(updateBlogCategoryDto);
        _blogCategoryService.TUpdate(value);
        return Ok("The Blog Category section has been updated.");
    }
}