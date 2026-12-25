using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using OnlineEduUI.DTOs.BlogCategoryDtos;
using OnlineEduUI.DTOs.BlogDtos;

namespace OnlineEduUI.Areas.Admin.Controllers;

public class BlogController(IHttpClientFactory clientFactory) : AdminBaseController(clientFactory)
{
    public async Task<IActionResult> Index()
    {
        var values = await _client.GetFromJsonAsync<List<ResultBlogDto>>("blogs");
        return View(values);
    }

    public async Task<IActionResult> CreateBlog()
    {
        await LoadCategoriesAsync();
        return View(new CreateBlogDto { BlogDate = DateTime.Today });
    }

    [HttpPost]
    public async Task<IActionResult> CreateBlog(CreateBlogDto createBlogDto)
    {
        if (!ModelState.IsValid || !await IsSavedAsync(await _client.PostAsJsonAsync("blogs", createBlogDto)))
        {
            await LoadCategoriesAsync();
            return View(createBlogDto);
        }

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> UpdateBlog(int id)
    {
        var value = await _client.GetFromJsonAsync<UpdateBlogDto>($"blogs/{id}");
        await LoadCategoriesAsync();
        return View(value);
    }

    [HttpPost]
    public async Task<IActionResult> UpdateBlog(UpdateBlogDto updateBlogDto)
    {
        if (!ModelState.IsValid || !await IsSavedAsync(await _client.PutAsJsonAsync("blogs", updateBlogDto)))
        {
            await LoadCategoriesAsync();
            return View(updateBlogDto);
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public Task<IActionResult> DeleteBlog(int id)
    {
        return DeleteAsync($"blogs/{id}");
    }

    private async Task LoadCategoriesAsync()
    {
        var categories = await _client.GetFromJsonAsync<List<ResultBlogCategoryDto>>("blogcatagories");
        ViewBag.Categories = new SelectList(categories, "BlogCategoryId", "Name");
    }
}
