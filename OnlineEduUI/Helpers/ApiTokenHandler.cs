using System.Net.Http.Headers;
using Microsoft.AspNetCore.Authentication;

namespace OnlineEduUI.Helpers;

/// <summary>Adds the signed-in admin's API token to outgoing requests.</summary>
public class ApiTokenHandler(IHttpContextAccessor contextAccessor) : DelegatingHandler
{
    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        if (contextAccessor.HttpContext is { User.Identity.IsAuthenticated: true } context)
        {
            var token = await context.GetTokenAsync("access_token");
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }

        return await base.SendAsync(request, cancellationToken);
    }
}
