using System.Net;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using OnlineEduUI.DTOs.LoginDtos;
using OnlineEduUI.Helpers;

namespace OnlineEduUI.Areas.Admin.Controllers;

[Area("Admin")]
public class LoginController(IHttpClientFactory clientFactory) : Controller
{
    private readonly HttpClient _client = clientFactory.CreateClient(ApiClient.Name);

    [HttpGet("/Admin/Login")]
    public IActionResult Index()
    {
        return View();
    }

    [HttpPost("/Admin/Login")]
    public async Task<IActionResult> Index(LoginDto loginDto, string? returnUrl)
    {
        if (!ModelState.IsValid) return View(loginDto);

        var response = await _client.PostAsJsonAsync("auth/login", loginDto);
        if (!response.IsSuccessStatusCode)
        {
            ModelState.AddModelError(string.Empty, response.StatusCode switch
            {
                HttpStatusCode.Unauthorized => "The e-mail address or password is wrong.",
                HttpStatusCode.TooManyRequests => "Too many attempts. Please wait a minute and try again.",
                _ => "Sign-in is not available right now. Please try again."
            });
            return View(loginDto);
        }

        var token = (await response.Content.ReadFromJsonAsync<ResultTokenDto>())!;
        var identity = new ClaimsIdentity([new Claim(ClaimTypes.Name, loginDto.Email)],
            CookieAuthenticationDefaults.AuthenticationScheme);

        // The API token travels inside the encrypted cookie; the browser cannot read it.
        var properties = new AuthenticationProperties { ExpiresUtc = DateTimeOffset.UtcNow.AddSeconds(token.ExpiresIn) };
        properties.StoreTokens([new AuthenticationToken { Name = "access_token", Value = token.AccessToken }]);
        await HttpContext.SignInAsync(new ClaimsPrincipal(identity), properties);

        return Url.IsLocalUrl(returnUrl) ? LocalRedirect(returnUrl) : Redirect("/Admin");
    }

    [HttpPost("/Admin/Logout")]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync();
        return RedirectToAction(nameof(Index));
    }
}
