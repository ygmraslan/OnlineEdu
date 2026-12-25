using System.Net;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using OnlineEduUI.Helpers;

namespace OnlineEduUI.Areas.Admin.Controllers;

[Authorize]
[Area("Admin")]
[Route("[area]/[controller]/[action]/{id?}")]
public abstract class AdminBaseController(IHttpClientFactory clientFactory) : Controller
{
    protected readonly HttpClient _client = clientFactory.CreateClient(ApiClient.Name);

    /// <summary>Asks for a new sign-in when the API no longer accepts the token.</summary>
    public override void OnActionExecuted(ActionExecutedContext context)
    {
        if (context.Exception is HttpRequestException { StatusCode: HttpStatusCode.Unauthorized })
        {
            context.ExceptionHandled = true;
            context.Result = Redirect("/Admin/Login");
        }

        base.OnActionExecuted(context);
    }

    /// <summary>Adds the API's answer to the form when a save fails, so the user sees why.</summary>
    protected async Task<bool> IsSavedAsync(HttpResponseMessage response)
    {
        if (response.IsSuccessStatusCode) return true;

        ModelState.AddModelError(string.Empty, await ReadErrorAsync(response));
        return false;
    }

    protected async Task<IActionResult> DeleteAsync(string url)
    {
        var response = await _client.DeleteAsync(url);
        if (!response.IsSuccessStatusCode)
            TempData["Error"] = await ReadErrorAsync(response);

        return RedirectToAction("Index");
    }

    private static async Task<string> ReadErrorAsync(HttpResponseMessage response)
    {
        if (response.StatusCode == HttpStatusCode.Unauthorized) response.EnsureSuccessStatusCode();

        // Conflict answers carry a sentence meant for the user; others are technical.
        return response.StatusCode == HttpStatusCode.Conflict
            ? await response.Content.ReadAsStringAsync()
            : $"The operation could not be completed ({(int)response.StatusCode}).";
    }
}
