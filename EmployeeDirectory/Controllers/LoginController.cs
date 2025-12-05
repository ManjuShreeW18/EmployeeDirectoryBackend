using EmployeeDirectory.Data;
using EmployeeDirectory.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.EntityFrameworkCore;

namespace EmployeeDirectory.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LoginController : ControllerBase
    {
        private readonly EmployeeDbContext _dbContext;
        private readonly IConfiguration _config;

        public LoginController(EmployeeDbContext dbContext, IConfiguration config)
        {
            _dbContext = dbContext;
            _config = config;
        }

        // User login and token generation
        [HttpPost("Login")]
        public async Task<IActionResult> Login([FromBody] LoginDTO model)
        {
            if (!ModelState.IsValid)
                return BadRequest("Invalid data");

            // Find user by email
            var user = await _dbContext.Employees
                .FirstOrDefaultAsync(u => u.Email == model.Username);

            if (user == null)
                return Unauthorized("Invalid username or password");

            // Verify password
            bool valid = BCrypt.Net.BCrypt.Verify(model.Password, user.Password);
            if (!valid)
                return Unauthorized("Invalid username or password");

            // Read JWT config
            var jwt = _config.GetSection("JwtSettings");
            var secret = jwt["Secret"];
            var issuer = jwt["Issuer"];
            var audience = jwt["Audience"];

            if (string.IsNullOrWhiteSpace(secret))
                return StatusCode(500, "JWT secret not configured.");

            var key = Encoding.ASCII.GetBytes(secret);

            // Build token
            var tokenHandler = new JwtSecurityTokenHandler();
            var descriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[]
                {
                    new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                    new Claim(ClaimTypes.Name, user.Email),
                    new Claim(ClaimTypes.Role, user.Role),
                    new Claim("employeeId", user.Id.ToString()),
                    new Claim("fullname", user.FullName),
                    new Claim("department", user.Department),
                }),
                Expires = DateTime.UtcNow.AddHours(1),
                Issuer = issuer,
                Audience = audience,
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(key),
                    SecurityAlgorithms.HmacSha256Signature)
            };

            var token = tokenHandler.CreateToken(descriptor);

            // Return response
            return Ok(new
            {
                Username = user.Email,
                Role = user.Role,
                Token = tokenHandler.WriteToken(token)
            });
        }
    }
}
