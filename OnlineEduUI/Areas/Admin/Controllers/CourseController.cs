using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using OnlineEduUI.DTOs.CourseCategoryDtos;
using OnlineEduUI.DTOs.CourseDtos;

namespace OnlineEduUI.Areas.Admin.Controllers;

public class CourseController(IHttpClientFactory clientFactory) : AdminBaseController(clientFactory)
{
    public async Task<IActionResult> Index()
    {
        var values = await _client.GetFromJsonAsync<List<ResultCourseDto>>("courses");
        return View(values);
    }

    public async Task<IActionResult> CreateCourse()
    {
        await LoadCategoriesAsync();
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> CreateCourse(CreateCourseDto createCourseDto)
    {
        if (!ModelState.IsValid || !await IsSavedAsync(await _client.PostAsJsonAsync("courses", createCourseDto)))
        {
            await LoadCategoriesAsync();
            return View(createCourseDto);
        }

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> UpdateCourse(int id)
    {
        var value = await _client.GetFromJsonAsync<UpdateCourseDto>($"courses/{id}");
        await LoadCategoriesAsync();
        return View(value);
    }

    [HttpPost]
    public async Task<IActionResult> UpdateCourse(UpdateCourseDto updateCourseDto)
    {
        if (!ModelState.IsValid || !await IsSavedAsync(await _client.PutAsJsonAsync("courses", updateCourseDto)))
        {
            await LoadCategoriesAsync();
            return View(updateCourseDto);
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public Task<IActionResult> DeleteCourse(int id)
    {
        return DeleteAsync($"courses/{id}");
    }

    private async Task LoadCategoriesAsync()
    {
        var categories = await _client.GetFromJsonAsync<List<ResultCourseCategoryDto>>("coursecatagories");
        ViewBag.Categories = new SelectList(categories, "CourseCategoryId", "Name");
    }
}
