using Microsoft.AspNetCore.Mvc;
using OnlineEduUI.DTOs.AboutDtos;

namespace OnlineEduUI.Areas.Admin.Controllers;

public class AboutController(IHttpClientFactory clientFactory) : AdminBaseController(clientFactory)
{
    public async Task<IActionResult> Index()
    {
        var values = await _client.GetFromJsonAsync<List<ResultAboutDto>>("abouts");
        return View(values);
    }

    public IActionResult CreateAbout()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> CreateAbout(CreateAboutDto createAboutDto)
    {
        if (!ModelState.IsValid || !await IsSavedAsync(await _client.PostAsJsonAsync("abouts", createAboutDto)))
        {
            return View(createAboutDto);
        }

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> UpdateAbout(int id)
    {
        var value = await _client.GetFromJsonAsync<UpdateAboutDto>($"abouts/{id}");
        return View(value);
    }

    [HttpPost]
    public async Task<IActionResult> UpdateAbout(UpdateAboutDto updateAboutDto)
    {
        if (!ModelState.IsValid || !await IsSavedAsync(await _client.PutAsJsonAsync("abouts", updateAboutDto)))
        {
            return View(updateAboutDto);
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public Task<IActionResult> DeleteAbout(int id)
    {
        return DeleteAsync($"abouts/{id}");
    }
}
