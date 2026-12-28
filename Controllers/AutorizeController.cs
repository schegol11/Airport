using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using AirportApi.Models;
using AirportApi.Models.Data;
using AirportApi.Models.Dto;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

namespace AirportApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AutorizeController : ControllerBase
    {
        private readonly UsersdbContext db;
        private readonly PasswordHasher<User> hasher = new();

        public AutorizeController(UsersdbContext _db)
        {
            db = _db;
        }

        [HttpPost("register")]
        public async Task<ActionResult> Register([FromBody] UserDto dto)
        {
            if (await db.Users.FindAsync(dto.Login) != null)
                return Conflict(new { message = "Логин занят" });
            var user = new User { Login = dto.Login };
            user.PasswordHash = hasher.HashPassword(user, dto.Password);
            db.Users.Add(user);
            await db.SaveChangesAsync();
            return Ok(new { user.Login });
        }

        [HttpPost("login")]
        public async Task<ActionResult<string>> Login([FromBody] UserDto dto)
        {
            User? user = await db.Users.FindAsync(dto.Login);
            if (user == null || hasher.VerifyHashedPassword(user, user.PasswordHash, dto.Password)
                    == PasswordVerificationResult.Failed)
                return Unauthorized();

            var claims = new List<Claim> { new Claim(ClaimTypes.Name, user.Login) };
            var jwt = new JwtSecurityToken(
                issuer: AuthOptions.ISSUER,
                audience: AuthOptions.AUDIENCE,
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(60),
                signingCredentials: new SigningCredentials(AuthOptions.GetSymmetricSecurityKey(), SecurityAlgorithms.HmacSha256));
            return new JwtSecurityTokenHandler().WriteToken(jwt);
        }
    }
}
