
using BetFounders.Models;

namespace BetFounders.Services
{
    public interface IAuthenticationService
    {
        Task<LoginResult> Register(RegisterRequest request);
        Task<LoginResult> Login(LoginRequest request);
    }

}
