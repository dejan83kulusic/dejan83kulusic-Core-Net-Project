using Core_Net_Project.Model;
using System.Security.Claims;

namespace Core_Net_Project.Services
{
    public class OAuthService : IOAuthService
    {
        private readonly Dictionary<string, DateTime> _tokens = new();
        private readonly string _adminUsername = "admin";
        private readonly string _adminPassword = "password";

        public async Task<AuthToken?> AuthenticateAsync(string username, string password)
        {
            if (username == _adminUsername && password == _adminPassword)
            {
                var token = Guid.NewGuid().ToString();
                var expiration = DateTime.UtcNow.AddHours(1);

                _tokens[token] = expiration;

                return await Task.FromResult(new AuthToken
                {
                    Token = token,
                    Expiration = expiration
                });
            }

            return null;
        }

        public async Task<ClaimsPrincipal?> ValidateTokenAsync(string token)
        {
            if (_tokens.TryGetValue(token, out var expiration) && expiration > DateTime.UtcNow)
            {
                var claims = new[]
                {
                    new Claim(ClaimTypes.Name, _adminUsername),
                    new Claim(ClaimTypes.Role, "Admin")
                };

                var identity = new ClaimsIdentity(claims, "Custom");
                var principal = new ClaimsPrincipal(identity);

                return await Task.FromResult(principal);
            }

            return await Task.FromResult<ClaimsPrincipal?>(null);
        }
    }
}
