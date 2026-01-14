using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using BCrypt.Net;
using DigiLap.Data;
using DigiLap.DTOs;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using DigiLap.Models;
using System.Reflection.Metadata.Ecma335;




namespace DigiLap.Services
{
    public class AuthService: IAuthService
    {
        private readonly ApplicationDbContext _context;
        private readonly IConfiguration _configuration;

        public AuthService(ApplicationDbContext context, IConfiguration configuration )
        {
            _context = context;
            _configuration = configuration;
        }

        public async Task<AuthResponseDto> Register(RegisterDto registerDto)
        {
            if(await _context.Users.AnyAsync(u=>u.Email==registerDto.Email))
            {
                throw new Exception("Email already Exists");
            }
            var user = new User
            {
                Name = registerDto.Name,
                Email = registerDto.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(registerDto.Password)

            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            var cart = new Cart { userId = user.Id };
            _context.Carts.Add(cart);
            await _context.SaveChangesAsync();

            return new AuthResponseDto
            {
                UserId=user.Id,
                Name=user.Name,
                Email=user.Email,
                Role=user.Role,
                Token=GenerateJwtToken(user)
            };
        }
        public async Task<AuthResponseDto>Login(LoginDto loginDto)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == loginDto.Email);
            if (user==null||!BCrypt.Net.BCrypt.Verify(loginDto.Password,user.PasswordHash))
                {
                throw new Exception("Invalid Email or Password");
            }
            return new AuthResponseDto
            {
                UserId = user.Id,
                Name = user.Name,
                Email = user.Email,
                Role = user.Role,
                Token = GenerateJwtToken(user)
            };
        }


        public string GenerateJwtToken(User user)
        {
            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier,user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.Name),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.Role)
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:key"]));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                 claims: claims,
                 expires: DateTime.Now.AddDays(7),
                 signingCredentials: creds);
        

        return new JwtSecurityTokenHandler().WriteToken(token);

        }
    }
}
