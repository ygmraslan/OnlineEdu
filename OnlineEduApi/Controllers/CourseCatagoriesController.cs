using AutoMapper;
using Business.Abstract;
using DTO.DTOs.CourseCategoryDtos;
using Entity.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace OnlineEduApi.Controllers;
[Route("api/[controller]")]
[ApiController]
public class CourseCatagoriesController(IGenericService<CourseCategory> _courseCategoryService,IMapper _mapper, ICourseService _courseService): ControllerBase
{
    [HttpGet]
    public IActionResult Get()
    {
        var values = _courseCategoryService.TGetList();
        return Ok(values);
    }

    [AllowAnonymous]
    [HttpGet("GetShownCategories")]
    public IActionResult GetShownCategories()
    {
        var values = _courseCategoryService.TGetFilteredList(x => x.IsShown);
        return Ok(values);
    }

    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        var value = _courseCategoryService.TGetById(id);
        return value is null ? NotFound() : Ok(value);
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        if (_courseCategoryService.TGetById(id) is null) return NotFound();
        if (_courseService.TFilteredCount(x => x.CourseCategoryId == id) > 0)
            return Conflict("This category still has courses. Move or delete them first.");
        _courseCategoryService.TDelete(id);
        return Ok("The Course Category section has been deleted.");
    }

    [HttpPost]
    public IActionResult Create(CreateCourseCategoryDto createCourseCategoryDto)
    {
        var newValue=_mapper.Map<CourseCategory>(createCourseCategoryDto);
        _courseCategoryService.TCrate(newValue);
        return Ok("The Course Category section has been created.");
    }

    [HttpPut]
    public IActionResult Update(UpdateCourseCategoryDto updateCourseCategoryDto)
    {
        var value= _mapper.Map<CourseCategory>(updateCourseCategoryDto);
        _courseCategoryService.TUpdate(value);
        return Ok("The Course Category section has been updated.");
    } 
}