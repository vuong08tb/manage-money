using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.DTOs.User;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly AppDbContext _context;
        public UsersController(AppDbContext context)
        {
            _context = context;
        }
        // get : api/users
        [HttpGet]
        public async Task<ActionResult<List<UserDto>>> GetAll()
        {
            var users = await _context.Users.Select(
                x => new UserDto
                {
                    Id = x.Id,
                    FullName = x.FullName,
                    UserName = x.UserName,
                    Email = x.Email,
                    Role = x.Role
                }).ToListAsync();
            return Ok(users);
        }
        // get : api/users/{id}
        [HttpGet]
        [Route("{id}")]
        public async Task<ActionResult<List<UserDto>>> GetById(int id)
        {
            var user = await _context.Users.FirstOrDefaultAsync(x => x.Id == id);
            if (user == null)
            {
                return NotFound();
            }
            var result = new UserDto
            {
                Id = user.Id,
                FullName = user.FullName,
                UserName = user.UserName,
                Email = user.Email,
                Role = user.Role
            };
            return Ok(result);
        }
        // POST api/users
        [HttpPost]
        public async Task<ActionResult> Create(CreateUserDto dto)
        {
            var user = new User
            {
                FullName = dto.FullName,
                UserName = dto.UserName,
                Email = dto.Email,
                PasswordHash = dto.PasswordHash,
                Role = dto.Role
            };
            await _context.Users.AddAsync(user);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetById), new { id = user.Id }, user);
        }
        // Put : api/users/1
        [HttpPut]
        [Route("{id}")]
        public async Task<ActionResult> Update(UpdateUserDto dto, int id)
        {
            var user = await _context.Users.FindAsync(id);
            if(user == null)
            {
                return NotFound();
            }
            user.FullName = dto.FullName;
            user.UserName = dto.UserName;
            user.Email = dto.Email;
            user.Role = dto.Role;
            await _context.SaveChangesAsync();
            return NoContent();
        }
        // DELETE api/users/1
        [HttpDelete("{id}")]
        public async Task<ActionResult>Delete(int id)
        {
            var user =await _context.Users.FindAsync(id);
            if (user == null)
            {
                return NotFound();
            }
            _context.Users.Remove(user);
            await _context .SaveChangesAsync();

            return NoContent();
        }
    }
}
