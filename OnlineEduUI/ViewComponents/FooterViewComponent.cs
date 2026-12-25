using Microsoft.AspNetCore.Mvc;
using OnlineEduUI.DTOs.ContactDtos;
using OnlineEduUI.DTOs.SocialMediaDtos;
using OnlineEduUI.Helpers;
using OnlineEduUI.Models;

namespace OnlineEduUI.ViewComponents;

public class FooterViewComponent(IHttpClientFactory clientFactory) : ViewComponent
{
    private readonly HttpClient _client = clientFactory.CreateClient(ApiClient.Name);

    public async Task<IViewComponentResult> InvokeAsync()
    {
        try
        {
            return View(new FooterViewModel
            {
                Contact = (await _client.GetFromJsonAsync<List<ResultContactDto>>("contacts"))?.FirstOrDefault(),
                SocialMedias = await _client.GetFromJsonAsync<List<ResultSocialMediaDto>>("socialmedias") ?? []
            });
        }
        catch (HttpRequestException)
        {
            // The error page uses this footer too; it must still open while the API is down.
            return View(new FooterViewModel());
        }
    }
}
