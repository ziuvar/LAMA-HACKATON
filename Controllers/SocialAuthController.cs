using System.Linq;
using System.Security.Claims;
using LamaMembers.App.Auth;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;

namespace LamaMembers.App.Controllers;

[Route("auth")]
public class SocialAuthController : Controller
{
    [HttpGet("social/{provider}")]
    public async Task<IActionResult> SocialLogin(string provider, [FromQuery] string? returnUrl = "/")
    {
        var user = FakeUserStore.FromProvider(provider);
        if (user is null)
        {
            return BadRequest("Proveedor no soportado.");
        }

        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.Name, user.DisplayName),
            new Claim(ClaimTypes.Email, user.Username),
            new Claim("auth_provider", provider)
        };

        claims.AddRange(user.Roles.Select(role => new Claim(ClaimTypes.Role, role)));

        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        var principal = new ClaimsPrincipal(identity);
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal, new AuthenticationProperties
        {
            IsPersistent = true
        });

        var target = string.IsNullOrWhiteSpace(returnUrl) ? "/" : returnUrl;
        return LocalRedirect(target);
    }
}
