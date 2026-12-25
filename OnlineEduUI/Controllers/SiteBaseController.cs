using Microsoft.AspNetCore.Mvc;
using OnlineEduUI.Helpers;

namespace OnlineEduUI.Controllers;

public abstract class SiteBaseController(IHttpClientFactory clientFactory) : Controller
{
    protected readonly HttpClient _client = clientFactory.CreateClient(ApiClient.Name);

    protected async Task<List<T>> GetListAsync<T>(string url)
    {
        return await _client.GetFromJsonAsync<List<T>>(url) ?? [];
    }
}
