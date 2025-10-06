using Library_Api.Data;
using Library_Api.Dtos;
using Library_Api.Models;
using Library_Api.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;


namespace Library_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly LibraryContext _db;
        private readonly ITokenService _tokenService;
        private readonly IPasswordHasher<Member> _passwordHasher;


        public AuthController(LibraryContext db, ITokenService tokenService, IPasswordHasher<Member> passwordHasher)
        {
            _db = db;
            _tokenService = tokenService;
            _passwordHasher = passwordHasher;
        }


        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            if (await _db.Members.AnyAsync(m => m.Email == dto.Email))
                return Conflict(new { message = "Email already registered." });


            var member = new Member { Name = dto.Name, Email = dto.Email, Phone = dto.Phone, JoinDate = DateTime.UtcNow };
            member.PasswordHash = _passwordHasher.HashPassword(member, dto.Password);


            _db.Members.Add(member);
            await _db.SaveChangesAsync();


            var token = _tokenService.CreateToken(member);
            return Ok(new { token });
        }


        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var member = await _db.Members.FirstOrDefaultAsync(m => m.Email == dto.Email);
            if (member == null) return Unauthorized(new { message = "Invalid credentials." });


            var res = _passwordHasher.VerifyHashedPassword(member, member.PasswordHash, dto.Password);
            if (res == PasswordVerificationResult.Failed) return Unauthorized(new { message = "Invalid credentials." });


            var token = _tokenService.CreateToken(member);
            return Ok(new { token });
        }
    }
}
