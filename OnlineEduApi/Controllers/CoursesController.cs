using AutoMapper;
using Business.Abstract;
using DTO.DTOs.CourseDtos;
using Entity.Entities;
using Microsoft.AspNetCore.Mvc;

namespace OnlineEduApi.Controllers;
[Route("api/[controller]")]
[ApiController]
public class CoursesController(IGenericService<Course> _courseService,IMapper _mapper): ControllerBase
{
    [HttpGet]
    public IActionResult Get()
    {
        var values = _courseService.TGetList();
        return Ok(values);
    }

    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        var value = _courseService.TGetById(id);
        return Ok(value);
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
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