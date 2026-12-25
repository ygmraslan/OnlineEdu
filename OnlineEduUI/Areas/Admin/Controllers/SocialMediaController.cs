using Microsoft.AspNetCore.Mvc;
using OnlineEduUI.DTOs.SocialMediaDtos;

namespace OnlineEduUI.Areas.Admin.Controllers;

public class SocialMediaController(IHttpClientFactory clientFactory) : AdminBaseController(clientFactory)
{
    public async Task<IActionResult> Index()
    {
        var values = await _client.GetFromJsonAsync<List<ResultSocialMediaDto>>("socialmedias");
        return View(values);
    }

    public IActionResult CreateSocialMedia()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> CreateSocialMedia(CreateSocialMediaDto createSocialMediaDto)
    {
        if (!ModelState.IsValid || !await IsSavedAsync(await _client.PostAsJsonAsync("socialmedias", createSocialMediaDto)))
        {
            return View(createSocialMediaDto);
        }

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> UpdateSocialMedia(int id)
    {
        var value = await _client.GetFromJsonAsync<UpdateSocialMediaDto>($"socialmedias/{id}");
        return View(value);
    }

    [HttpPost]
    public async Task<IActionResult> UpdateSocialMedia(UpdateSocialMediaDto updateSocialMediaDto)
    {
        if (!ModelState.IsValid || !await IsSavedAsync(await _client.PutAsJsonAsync("socialmedias", updateSocialMediaDto)))
        {
            return View(updateSocialMediaDto);
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public Task<IActionResult> DeleteSocialMedia(int id)
    {
        return DeleteAsync($"socialmedias/{id}");
    }
}
