using ASPHw13._0.Data;
using ASPHw13._0.DTO;
using ASPHw13._0.Model;

namespace ASPHw13._0.Services
{
    public interface ITokenService
    {
        Task<AccessTokenResult> CreateAccessTokenAsync(User user);
        Task<RefreshTokenResult> CreateRefreshTokenAsync(User user);
        Task<AuthResponse?> RefreshAsync(string refreshToken);
        Task<bool> RevokeAsync(string refreshToken);
    }
}
