using Microsoft.AspNetCore.Mvc;
using OnlineEduUI.DTOs.AboutDtos;
using OnlineEduUI.Helpers;

namespace OnlineEduUI.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Route("[area]/[controller]/[action]/{id?}")]
    
    public class AboutController: Controller
    {
        private readonly HttpClient _client =HttpClientInstance.CreateClient();
        
        public async Task<IActionResult> Index()
        {
            var values =await _client.GetFromJsonAsync<List<ResultAboutDto>>
                ("abouts");
            return View(values);
        }

    }
}