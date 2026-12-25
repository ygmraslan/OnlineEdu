using System.Net;
using Microsoft.AspNetCore.Mvc;
using OnlineEduUI.DTOs.ContactDtos;
using OnlineEduUI.DTOs.MessageDtos;
using OnlineEduUI.DTOs.SubscriberDtos;

namespace OnlineEduUI.Controllers;

public class ContactController(IHttpClientFactory clientFactory) : SiteBaseController(clientFactory)
{
    public async Task<IActionResult> Index()
    {
        await LoadContactAsync();
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Index(CreateMessageDto createMessageDto)
    {
        if (ModelState.IsValid)
        {
            var response = await _client.PostAsJsonAsync("messages", createMessageDto);
            if (response.IsSuccessStatusCode)
            {
                TempData["Success"] = "Thank you. Your message has been sent.";
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError(string.Empty, "Your message could not be sent. Please try again.");
        }

        await LoadContactAsync();
        return View(createMessageDto);
    }

    [HttpPost]
    public async Task<IActionResult> Subscribe(CreateSubscriberDto createSubscriberDto)
    {
        // Set here, so a visitor cannot choose it through the form.
        createSubscriberDto.IsActive = true;

        if (!ModelState.IsValid)
        {
            TempData["SubscribeMessage"] = "Please enter a valid e-mail address.";
        }
        else
        {
            var response = await _client.PostAsJsonAsync("subscribers", createSubscriberDto);
            TempData["SubscribeMessage"] = response.StatusCode switch
            {
                HttpStatusCode.OK => "Thank you for subscribing.",
                HttpStatusCode.Conflict => "This e-mail address is already subscribed.",
                _ => "Your subscription could not be saved. Please try again."
            };
        }

        return Redirect(Url.Action("Index", "Home") + "#subscribe");
    }

    private async Task LoadContactAsync()
    {
        ViewBag.Contact = (await GetListAsync<ResultContactDto>("contacts")).FirstOrDefault();
    }
}
