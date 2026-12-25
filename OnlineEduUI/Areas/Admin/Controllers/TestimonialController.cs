using Microsoft.AspNetCore.Mvc;
using OnlineEduUI.DTOs.TestimonialDtos;

namespace OnlineEduUI.Areas.Admin.Controllers;

public class TestimonialController(IHttpClientFactory clientFactory) : AdminBaseController(clientFactory)
{
    public async Task<IActionResult> Index()
    {
        var values = await _client.GetFromJsonAsync<List<ResultTestimonialDto>>("testimonials");
        return View(values);
    }

    public IActionResult CreateTestimonial()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> CreateTestimonial(CreateTestimonialDto createTestimonialDto)
    {
        if (!ModelState.IsValid || !await IsSavedAsync(await _client.PostAsJsonAsync("testimonials", createTestimonialDto)))
        {
            return View(createTestimonialDto);
        }

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> UpdateTestimonial(int id)
    {
        var value = await _client.GetFromJsonAsync<UpdateTestimonialDto>($"testimonials/{id}");
        return View(value);
    }

    [HttpPost]
    public async Task<IActionResult> UpdateTestimonial(UpdateTestimonialDto updateTestimonialDto)
    {
        if (!ModelState.IsValid || !await IsSavedAsync(await _client.PutAsJsonAsync("testimonials", updateTestimonialDto)))
        {
            return View(updateTestimonialDto);
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public Task<IActionResult> DeleteTestimonial(int id)
    {
        return DeleteAsync($"testimonials/{id}");
    }
}
