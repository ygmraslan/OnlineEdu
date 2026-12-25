using Microsoft.AspNetCore.Mvc;
using OnlineEduUI.DTOs.ContactDtos;

namespace OnlineEduUI.Areas.Admin.Controllers;

public class ContactController(IHttpClientFactory clientFactory) : AdminBaseController(clientFactory)
{
    public async Task<IActionResult> Index()
    {
        var values = await _client.GetFromJsonAsync<List<ResultContactDto>>("contacts");
        return View(values);
    }

    public IActionResult CreateContact()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> CreateContact(CreateContactDto createContactDto)
    {
        if (!ModelState.IsValid || !await IsSavedAsync(await _client.PostAsJsonAsync("contacts", createContactDto)))
        {
            return View(createContactDto);
        }

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> UpdateContact(int id)
    {
        var value = await _client.GetFromJsonAsync<UpdateContactDto>($"contacts/{id}");
        return View(value);
    }

    [HttpPost]
    public async Task<IActionResult> UpdateContact(UpdateContactDto updateContactDto)
    {
        if (!ModelState.IsValid || !await IsSavedAsync(await _client.PutAsJsonAsync("contacts", updateContactDto)))
        {
            return View(updateContactDto);
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public Task<IActionResult> DeleteContact(int id)
    {
        return DeleteAsync($"contacts/{id}");
    }
}
