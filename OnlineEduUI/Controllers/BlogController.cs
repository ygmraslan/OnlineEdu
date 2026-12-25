using System.Net;
using Microsoft.AspNetCore.Mvc;
using OnlineEduUI.DTOs.BlogDtos;

namespace OnlineEduUI.Controllers;

public class BlogController(IHttpClientFactory clientFactory) : SiteBaseController(clientFactory)
{
    public async Task<IActionResult> Index()
    {
        return View(await GetListAsync<ResultBlogDto>("blogs"));
    }

    public async Task<IActionResult> Detail(int id)
    {
        var response = await _client.GetAsync($"blogs/{id}");
        if (response.StatusCode == HttpStatusCode.NotFound) return NotFound();

        response.EnsureSuccessStatusCode();
        return View(await response.Content.ReadFromJsonAsync<ResultBlogDto>());
    }
}
