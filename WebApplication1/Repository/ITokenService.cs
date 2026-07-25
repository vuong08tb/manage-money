using WebApplication1.Models;

namespace WebApplication1.Repository
{
    public interface ITokenService
    {
        string CreateToken(User user);
    }
}
