using Microsoft.AspNetCore.Mvc;
using OnlineEduUI.DTOs.BannerDtos;

namespace OnlineEduUI.Areas.Admin.Controllers;

public class BannerController(IHttpClientFactory clientFactory) : AdminBaseController(clientFactory)
{
    public async Task<IActionResult> Index()
    {
        var values = await _client.GetFromJsonAsync<List<ResultBannerDto>>("banners");
        return View(values);
    }

    public IActionResult CreateBanner()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> CreateBanner(CreateBannerDto createBannerDto)
    {
        if (!ModelState.IsValid || !await IsSavedAsync(await _client.PostAsJsonAsync("banners", createBannerDto)))
        {
            return View(createBannerDto);
        }

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> UpdateBanner(int id)
    {
        var value = await _client.GetFromJsonAsync<UpdateBannerDto>($"banners/{id}");
        return View(value);
    }

    [HttpPost]
    public async Task<IActionResult> UpdateBanner(UpdateBannerDto updateBannerDto)
    {
        if (!ModelState.IsValid || !await IsSavedAsync(await _client.PutAsJsonAsync("banners", updateBannerDto)))
        {
            return View(updateBannerDto);
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public Task<IActionResult> DeleteBanner(int id)
    {
        return DeleteAsync($"banners/{id}");
    }
}
