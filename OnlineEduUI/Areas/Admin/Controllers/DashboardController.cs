using Microsoft.AspNetCore.Mvc;
using OnlineEduUI.DTOs.StatisticDtos;

namespace OnlineEduUI.Areas.Admin.Controllers;

public class DashboardController(IHttpClientFactory clientFactory) : AdminBaseController(clientFactory)
{
    [Route("/Admin")]
    [Route("/Admin/Dashboard/Index")]
    public async Task<IActionResult> Index()
    {
        var values = await _client.GetFromJsonAsync<ResultStatisticDto>("statistics");
        return View(values);
    }
}
