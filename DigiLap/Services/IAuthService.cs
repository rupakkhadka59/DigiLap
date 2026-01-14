using DigiLap.DTOs;

namespace DigiLap.Services
{
    public class IAuthService
    {

        Task<AuthResponseDto> Register(RegisterDto registerDto);
        Task<AuthResponseDto>Login(LoginDto loginDto);
        string GeneratejwtToken(User user);
    }
}
