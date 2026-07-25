using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.DTOs.Auth;
using WebApplication1.Models;

namespace WebApplication1.Repository
{
    public class AuthRepository : IAuthRepository
    {
        private readonly AppDbContext _context;
        private readonly ITokenService _tokenService;
        public AuthRepository(AppDbContext context, ITokenService tokenService)
        {
            _context = context;
            _tokenService = tokenService;
        }
        //Task<string?> RegisterAsync(RegisterDto registerDto);
        public async Task<string?>RegisterAsync(RegisterDto registerDto)
        {
            // kiểm tra username hoặc email đã tồn tại chưa
            var userNameExists = await _context.Users.AnyAsync(u => u.UserName == registerDto.UserName);
            if (userNameExists)
            {
                return null;
            }
            var emailExists = await _context.Users.AnyAsync(u => u.Email == registerDto.Email);
            if (emailExists)
            {
                return null;
            }
            var passwordHash = BCrypt.Net.BCrypt.HashPassword(registerDto.Password);
            var user = new User
            {
                FullName = registerDto.FullName,
                UserName = registerDto.UserName,
                Email = registerDto.Email,
                PasswordHash = passwordHash,
                Role = "Member",
                IsActive = true
            };
            await _context.Users.AddAsync(user);
            await _context.SaveChangesAsync();
            var token = _tokenService.CreateToken(user);
            return token;
        }
        // Task<string?> LoginAsync(LoginDto loginDto);
        public async Task<string?> LoginAsync(LoginDto dto)
        {
            // Tìm User
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.UserName == dto.UserName);
            if (user == null)
            {
                return null;
            }
            if (!user.IsActive)
            {
                return null;
            }
            // Kiểm tra mật khẩu
            var checkPassword =BCrypt.Net.BCrypt.Verify(
            dto.Password,
            user.PasswordHash);

            if (!checkPassword)
            {
                return null;
            }
            return _tokenService.CreateToken(user);

        }
    }

}
