using System.Security.Claims;
using System.Threading.Tasks;
using Core_Net_Project.Model;

namespace Core_Net_Project.Services
{
    public interface IOAuthService
    {
        Task<AuthToken?> AuthenticateAsync(string username, string password);
        Task<ClaimsPrincipal?> ValidateTokenAsync(string token);
    }
}
