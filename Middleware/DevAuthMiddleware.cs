using System.Security.Claims;

namespace LamaMembers.App.Middleware;

public class DevAuthMiddleware
{
    private readonly RequestDelegate _next;

    public DevAuthMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var authHeader = context.Request.Headers.Authorization.ToString();
        if (!string.IsNullOrEmpty(authHeader) && authHeader.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
        {
            var token = authHeader.Substring("Bearer ".Length).Trim();
            if (token == "devtoken")
            {
                var claims = new[]
                {
                    new Claim(ClaimTypes.Name, "devuser"),
                    new Claim(ClaimTypes.Role, "Admin")
                };
                var identity = new ClaimsIdentity(claims, "DevAuth");
                context.User = new ClaimsPrincipal(identity);
            }
        }

        await _next(context);
    }
}
