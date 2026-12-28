using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using NWSDB.Data.Context;
using NWSDB.Models.DTOs;
using NWSDB.Models.Entities;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace NWSDB.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly NwsdbDbContext _context;
        private readonly IConfiguration _configuration;

        public AuthController(
            NwsdbDbContext context,
            IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        // POST: api/Auth/register
        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterRequest request)
        {
            var existingUser = await _context.Users
                .FirstOrDefaultAsync(u => u.Username == request.Username);

            if (existingUser != null)
            {
                return BadRequest(new
                {
                    message = "Username already exists."
                });
            }

            var existingAccount = await _context.Customers
                .FirstOrDefaultAsync(c =>
                    c.AccountNumber == request.AccountNumber);

            if (existingAccount != null)
            {
                return BadRequest(new
                {
                    message = "Account number already exists."
                });
            }

            var user = new User
            {
                Username = request.Username,

                PasswordHash = BCrypt.Net.BCrypt.HashPassword(
                    request.Password
                ),

                // Customer role
                RoleId = 2
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            var customer = new Customer
            {
                UserId = user.UserId,
                FullName = request.FullName,
                AccountNumber = request.AccountNumber,
                Address = request.Address,
                Phone = request.Phone,
                Email = request.Email
            };

            _context.Customers.Add(customer);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Customer registered successfully.",
                userId = user.UserId,
                customerId = customer.CustomerId
            });
        }

        // POST: api/Auth/login
        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginRequest request)
        {
            var user = await _context.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(
                    u => u.Username == request.Username
                );

            if (user == null)
            {
                return Unauthorized(new
                {
                    message = "Invalid username or password."
                });
            }

            bool passwordValid =
                BCrypt.Net.BCrypt.Verify(
                    request.Password,
                    user.PasswordHash
                );

            if (!passwordValid)
            {
                return Unauthorized(new
                {
                    message = "Invalid username or password."
                });
            }

            var jwtKey =
                _configuration["Jwt:Key"];

            if (string.IsNullOrWhiteSpace(jwtKey))
            {
                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    new
                    {
                        message = "JWT configuration is missing."
                    }
                );
            }

            var claims = new List<Claim>
            {
                new Claim(
                    ClaimTypes.NameIdentifier,
                    user.UserId.ToString()
                ),

                new Claim(
                    ClaimTypes.Name,
                    user.Username
                ),

                new Claim(
                    ClaimTypes.Role,
                    user.Role?.RoleName ?? "Customer"
                )
            };

            var key =
                new SymmetricSecurityKey(
                    Encoding.UTF8.GetBytes(jwtKey)
                );

            var credentials =
                new SigningCredentials(
                    key,
                    SecurityAlgorithms.HmacSha256
                );

            double expireMinutes = 60;

            if (double.TryParse(
                _configuration["Jwt:ExpireMinutes"],
                out double configuredMinutes))
            {
                expireMinutes = configuredMinutes;
            }

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(
                    expireMinutes
                ),
                signingCredentials: credentials
            );

            var tokenString =
                new JwtSecurityTokenHandler()
                    .WriteToken(token);

            return Ok(new
            {
                message = "Login successful.",
                userId = user.UserId,
                username = user.Username,
                role = user.Role?.RoleName,
                token = tokenString
            });
        }
    }
}