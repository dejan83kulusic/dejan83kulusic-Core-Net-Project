using Core_Net_Project.Services;

namespace Core_Net_Project.Middleware
{
    public class OAuthMiddleware
    {
        private readonly RequestDelegate _next;

        public OAuthMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context, IOAuthService authService)
        {
            if (context.Request.Path.StartsWithSegments("/api") &&
                !context.Request.Path.StartsWithSegments("/api/auth/token"))
            {
                if (!context.Request.Headers.TryGetValue("Authorization", out var authHeader))
                {
                    context.Response.StatusCode = 401;
                    await context.Response.WriteAsync("Missing Authorization header");
                    return;
                }

                var token = authHeader.ToString().Replace("Bearer ", "").Trim();
                var principal = await authService.ValidateTokenAsync(token);

                if (principal == null)
                {
                    context.Response.StatusCode = 401;
                    await context.Response.WriteAsync("Invalid or expired token");
                    return;
                }

                context.User = principal;
            }

            await _next(context);
        }
    }
}
