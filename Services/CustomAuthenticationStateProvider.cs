using Microsoft.AspNetCore.Components.Authorization;
using System.Security.Claims;

namespace SaasMVP.Services;

public class CustomAuthenticationStateProvider : AuthenticationStateProvider
{
    private readonly ISessionService _sessionService;

    public CustomAuthenticationStateProvider(ISessionService sessionService)
    {
        _sessionService = sessionService;
    }

    public override async Task<AuthenticationState> GetAuthenticationStateAsync()
    {
        var user = await _sessionService.GetCurrentUserAsync();

        if (user != null)
        {
            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.Name),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim("Organization", user.Organization ?? string.Empty),
                new Claim("Plan", user.PlanName)
            };

            var identity = new ClaimsIdentity(claims, "CustomAuth");
            var principal = new ClaimsPrincipal(identity);

            return new AuthenticationState(principal);
        }

        return new AuthenticationState(new ClaimsPrincipal(new ClaimsIdentity()));
    }

    public void NotifyAuthenticationStateChanged()
    {
        NotifyAuthenticationStateChanged(GetAuthenticationStateAsync());
    }
}

