using Microsoft.AspNetCore.Mvc;
using OnlineEduUI.DTOs.SubscriberDtos;

namespace OnlineEduUI.Areas.Admin.Controllers;

public class SubscriberController(IHttpClientFactory clientFactory) : AdminBaseController(clientFactory)
{
    public async Task<IActionResult> Index()
    {
        var values = await _client.GetFromJsonAsync<List<ResultSubscriberDto>>("subscribers");
        return View(values);
    }

    public IActionResult CreateSubscriber()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> CreateSubscriber(CreateSubscriberDto createSubscriberDto)
    {
        if (!ModelState.IsValid || !await IsSavedAsync(await _client.PostAsJsonAsync("subscribers", createSubscriberDto)))
        {
            return View(createSubscriberDto);
        }

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> UpdateSubscriber(int id)
    {
        var value = await _client.GetFromJsonAsync<UpdateSubscriberDto>($"subscribers/{id}");
        return View(value);
    }

    [HttpPost]
    public async Task<IActionResult> UpdateSubscriber(UpdateSubscriberDto updateSubscriberDto)
    {
        if (!ModelState.IsValid || !await IsSavedAsync(await _client.PutAsJsonAsync("subscribers", updateSubscriberDto)))
        {
            return View(updateSubscriberDto);
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public Task<IActionResult> DeleteSubscriber(int id)
    {
        return DeleteAsync($"subscribers/{id}");
    }
}
