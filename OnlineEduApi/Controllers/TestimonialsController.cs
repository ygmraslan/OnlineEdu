using AutoMapper;
using Business.Abstract;
using DTO.DTOs.TestimonialDtos;
using Entity.Entities;
using Microsoft.AspNetCore.Mvc;

namespace OnlineEduApi.Controllers;
[Route("api/[controller]")]
[ApiController]
public class TestimonialsController(IGenericService<Testimonial> _testimonialService,IMapper _mapper):ControllerBase
{
    [HttpGet]
    public IActionResult Get()
    {
        var values = _testimonialService.TGetList();
        return Ok(values);
    }

    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        var value = _testimonialService.TGetById(id);
        return Ok(value);
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        _testimonialService.TDelete(id);
        return Ok("The Testimonial section has been deleted.");
    }

    [HttpPost]
    public IActionResult Create(CreateTestimonialDto createTestimonialDto)
    {
        var newValue=_mapper.Map<Testimonial>(createTestimonialDto);
        _testimonialService.TCrate(newValue);
        return Ok("The Testimonial section has been created.");
    }

    [HttpPut]
    public IActionResult Update(UpdateTestimonialDto updateTestimonialDto)
    {
        var value= _mapper.Map<Testimonial>(updateTestimonialDto);
        _testimonialService.TUpdate(value);
        return Ok("The Testimonial section has been updated.");
    } 
}