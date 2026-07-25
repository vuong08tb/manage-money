using WebApplication1.DTOs.Auth;

namespace WebApplication1.Repository
{
    public interface IAuthRepository
    {
        Task<string?> RegisterAsync(RegisterDto registerDto);
        Task<string?> LoginAsync(LoginDto loginDto);
        
    }
}
