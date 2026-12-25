using System.Security.Claims;
using Business.Abstract;
using DTO.DTOs.LoginDtos;
using Microsoft.AspNetCore.Authentication.BearerToken;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace OnlineEduApi.Controllers;
[Route("api/[controller]")]
[ApiController]
public class AuthController(IAdminUserService _adminUserService) : ControllerBase
{
    [AllowAnonymous]
    [EnableRateLimiting("login")]
    [HttpPost("login")]
    public IActionResult Login(LoginDto loginDto)
    {
        var user = _adminUserService.TLogin(loginDto.Email, loginDto.Password);
        if (user is null) return Unauthorized("The e-mail address or password is wrong.");

        var identity = new ClaimsIdentity(
        [
            new Claim(ClaimTypes.NameIdentifier, user.AdminUserId.ToString()),
            new Claim(ClaimTypes.Name, user.Email)
        ], BearerTokenDefaults.AuthenticationScheme);

        // The bearer handler answers with the access token.
        return SignIn(new ClaimsPrincipal(identity), BearerTokenDefaults.AuthenticationScheme);
    }
}
