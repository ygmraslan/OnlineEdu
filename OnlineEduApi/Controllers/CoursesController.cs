using AutoMapper;
using Business.Abstract;
using DTO.DTOs.CourseDtos;
using Entity.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace OnlineEduApi.Controllers;
[Route("api/[controller]")]
[ApiController]
public class CoursesController(ICourseService _courseService,IMapper _mapper): ControllerBase
{
    [HttpGet]
    public IActionResult Get()
    {
        var values = _mapper.Map<List<ResultCourseDto>>(_courseService.TGetCoursesWithCategories());
        return Ok(values);
    }

    [AllowAnonymous]
    [HttpGet("GetShownCourses")]
    public IActionResult GetShownCourses()
    {
        var courses = _courseService.TGetCoursesWithCategories().Where(x => x.IsShown).ToList();
        var values = _mapper.Map<List<ResultCourseDto>>(courses);
        return Ok(values);
    }

    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        var value = _mapper.Map<ResultCourseDto>(_courseService.TGetCourseWithCategory(id));
        return value is null ? NotFound() : Ok(value);
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        if (_courseService.TGetById(id) is null) return NotFound();
        _courseService.TDelete(id);
        return Ok("The Course section has been deleted.");
    }

    [HttpPost]
    public IActionResult Create(CreateCourseDto createCourseDto)
    {
        var newValue=_mapper.Map<Course>(createCourseDto);
        _courseService.TCrate(newValue);
        return Ok("The Course section has been created.");
    }

    [HttpPut]
    public IActionResult Update(UpdateCourseDto updateCourseDto)
    {
        var value= _mapper.Map<Course>(updateCourseDto);
        _courseService.TUpdate(value);
        return Ok("The Course section has been updated.");
    } 
}