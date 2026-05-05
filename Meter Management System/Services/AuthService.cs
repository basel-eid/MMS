using Meter_Management_System.Dtos;
using Meter_Management_System.Helpers;
using Meter_Management_System.Interfaces.AuthInterfaces;
using Meter_Management_System.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;

namespace Meter_Management_System.Services
{
    public class AuthService : IAuthService
    {
        private readonly UserManager<ApplicationUser> _usermanger;
        private readonly JWT _jwt;
        private readonly ILogger<AuthService> _logger;

        public AuthService(UserManager<ApplicationUser> userManager, IOptions<JWT> jwt, ILogger<AuthService> logger)
        {
            _usermanger = userManager;
            _jwt = jwt.Value;
            _logger = logger;
        }

        public async Task<string> CreateJwtToken(ApplicationUser user)
        {
            _logger.LogInformation("Generating JWT token for user: {Email}", user.Email);

            var userClaims = await _usermanger.GetClaimsAsync(user);
            var roles = await _usermanger.GetRolesAsync(user);

            var authClaims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, user.UserName!),
                new Claim(ClaimTypes.Email, user.Email!),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new Claim(ClaimTypes.NameIdentifier, user.Id)
            };

            foreach (var role in roles)
            {
                authClaims.Add(new Claim(ClaimTypes.Role, role));
            }

            var authSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwt.Key));

            var token = new JwtSecurityToken(
                issuer: _jwt.Issuer,
                audience: _jwt.Audience,
                expires: DateTime.UtcNow.AddDays(_jwt.DurationInDays),
                claims: authClaims,
                signingCredentials: new SigningCredentials(authSigningKey, SecurityAlgorithms.HmacSha256)
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        public async Task<AuthResultDTO> LoginAsync(LoginDTO model)
        {
            _logger.LogInformation("Login attempt for email: {Email}", model.Email);

            var user = await _usermanger.FindByEmailAsync(model.Email);

            if (user == null || !await _usermanger.CheckPasswordAsync(user, model.Password))
            {
                _logger.LogWarning("Invalid login attempt for email: {Email}", model.Email);
                return new AuthResultDTO { Message = "Invalid email or password" };
            }

            var roles = await _usermanger.GetRolesAsync(user);
            var token = await CreateJwtToken(user);

            _logger.LogInformation("User {Email} logged in successfully", model.Email);

            return new AuthResultDTO
            {
                IsAuthenticated = true,
                Token = token,
                Email = model.Email,
                Username = user.UserName,
                Roles = roles.ToList(),
                ExpiresOn = DateTime.UtcNow.AddDays(_jwt.DurationInDays),
                UserId = user.Id,
            };
        }

        public async Task<AuthResultDTO> RegisterAsync(RegisterDTO model)
        {
            _logger.LogInformation("Registration attempt for email: {Email}", model.Email);

            if (await _usermanger.FindByEmailAsync(model.Email) != null)
            {
                _logger.LogWarning("Registration failed: Email {Email} already exists", model.Email);
                return new AuthResultDTO { Message = "Email already exists" };
            }

            var user = new ApplicationUser
            {
                UserName = model.Email.Split('@')[0],
                Email = model.Email,
                FullName = model.FullName,
            };

            var result = await _usermanger.CreateAsync(user, model.Password);

            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                _logger.LogError("User registration failed for {Email}. Errors: {Errors}", model.Email, errors);
                return new AuthResultDTO { Message = errors };
            }

            _logger.LogInformation("User {Email} created successfully. Assigning 'Agent' role.", model.Email);
            await _usermanger.AddToRoleAsync(user, "Agent");

            var tokenString = await CreateJwtToken(user);

            return new AuthResultDTO
            {
                IsAuthenticated = true,
                Message = "User registered successfully!",
                Email = user.Email,
                Username = user.UserName,
                Token = tokenString,
                ExpiresOn = DateTime.UtcNow.AddDays(_jwt.DurationInDays),
                Roles = new List<string> { "Agent" }
            };
        }
    }
}
