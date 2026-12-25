using Microsoft.AspNetCore.Mvc;
using OnlineEduUI.DTOs.MessageDtos;

namespace OnlineEduUI.Areas.Admin.Controllers;

/// <summary>Messages are written by visitors, so the panel only reads and deletes them.</summary>
public class MessageController(IHttpClientFactory clientFactory) : AdminBaseController(clientFactory)
{
    public async Task<IActionResult> Index()
    {
        var values = await _client.GetFromJsonAsync<List<ResultMessageDto>>("messages");
        return View(values);
    }

    public async Task<IActionResult> MessageDetail(int id)
    {
        var value = await _client.GetFromJsonAsync<ResultMessageDto>($"messages/{id}");
        return View(value);
    }

    [HttpPost]
    public Task<IActionResult> DeleteMessage(int id)
    {
        return DeleteAsync($"messages/{id}");
    }
}
