using Microsoft.AspNetCore.Mvc;
using OnlineEduUI.DTOs.BlogCategoryDtos;

namespace OnlineEduUI.Areas.Admin.Controllers;

public class BlogCategoryController(IHttpClientFactory clientFactory) : AdminBaseController(clientFactory)
{
    public async Task<IActionResult> Index()
    {
        var values = await _client.GetFromJsonAsync<List<ResultBlogCategoryDto>>("blogcatagories");
        return View(values);
    }

    public IActionResult CreateBlogCategory()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> CreateBlogCategory(CreateBlogCategoryDto createBlogCategoryDto)
    {
        if (!ModelState.IsValid || !await IsSavedAsync(await _client.PostAsJsonAsync("blogcatagories", createBlogCategoryDto)))
        {
            return View(createBlogCategoryDto);
        }

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> UpdateBlogCategory(int id)
    {
        var value = await _client.GetFromJsonAsync<UpdateBlogCategoryDto>($"blogcatagories/{id}");
        return View(value);
    }

    [HttpPost]
    public async Task<IActionResult> UpdateBlogCategory(UpdateBlogCategoryDto updateBlogCategoryDto)
    {
        if (!ModelState.IsValid || !await IsSavedAsync(await _client.PutAsJsonAsync("blogcatagories", updateBlogCategoryDto)))
        {
            return View(updateBlogCategoryDto);
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public Task<IActionResult> DeleteBlogCategory(int id)
    {
        return DeleteAsync($"blogcatagories/{id}");
    }
}
