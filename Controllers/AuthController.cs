using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using tpmodul10_1302220002.Models;

namespace tpmodul10_1302220002.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IConfiguration _configuration;

        // Dummy user data for demonstration
        private static readonly List<User> _users = new List<User>
        {
            new User("admin", "admin123"),
            new User("fiona", "fiona123")
        };

        public AuthController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        [HttpPost("login")]
        public ActionResult<LoginResponse> Login([FromBody] LoginRequest request)
        {
            // Validate user credentials
            var user = _users.FirstOrDefault(u =>
                u.Username == request.Username && u.Password == request.Password);

            if (user == null)
            {
                return Unauthorized(new { message = "Username atau password salah" });
            }

            // Generate JWT token
            var token = GenerateJwtToken(user);

            var response = new LoginResponse
            {
                Token = token,
                Username = user.Username,
                Expiration = DateTime.UtcNow.AddHours(1)
            };

            return Ok(response);
        }

        private string GenerateJwtToken(User user)
        {
            var jwtKey = _configuration["Jwt:Key"] ?? "KPL_SecretKey_Modul10_1302220002_2024";
            var jwtIssuer = _configuration["Jwt:Issuer"] ?? "tpmodul10_1302220002";
            var jwtAudience = _configuration["Jwt:Audience"] ?? "tpmodul10_1302220002";

            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(ClaimTypes.Name, user.Username),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            var token = new JwtSecurityToken(
                issuer: jwtIssuer,
                audience: jwtAudience,
                claims: claims,
                expires: DateTime.UtcNow.AddHours(1),
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
