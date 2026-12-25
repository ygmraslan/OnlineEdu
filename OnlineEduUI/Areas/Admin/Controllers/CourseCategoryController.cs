using Microsoft.AspNetCore.Mvc;
using OnlineEduUI.DTOs.CourseCategoryDtos;

namespace OnlineEduUI.Areas.Admin.Controllers;

public class CourseCategoryController(IHttpClientFactory clientFactory) : AdminBaseController(clientFactory)
{
    public async Task<IActionResult> Index()
    {
        var values = await _client.GetFromJsonAsync<List<ResultCourseCategoryDto>>("coursecatagories");
        return View(values);
    }

    public IActionResult CreateCourseCategory()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> CreateCourseCategory(CreateCourseCategoryDto createCourseCategoryDto)
    {
        if (!ModelState.IsValid || !await IsSavedAsync(await _client.PostAsJsonAsync("coursecatagories", createCourseCategoryDto)))
        {
            return View(createCourseCategoryDto);
        }

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> UpdateCourseCategory(int id)
    {
        var value = await _client.GetFromJsonAsync<UpdateCourseCategoryDto>($"coursecatagories/{id}");
        return View(value);
    }

    [HttpPost]
    public async Task<IActionResult> UpdateCourseCategory(UpdateCourseCategoryDto updateCourseCategoryDto)
    {
        if (!ModelState.IsValid || !await IsSavedAsync(await _client.PutAsJsonAsync("coursecatagories", updateCourseCategoryDto)))
        {
            return View(updateCourseCategoryDto);
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public Task<IActionResult> DeleteCourseCategory(int id)
    {
        return DeleteAsync($"coursecatagories/{id}");
    }
}
