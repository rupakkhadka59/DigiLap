using System.ComponentModel.DataAnnotations;
using System.Runtime.CompilerServices;

namespace DigiLap.DTOs
{
    public class RegisterDto
            
    {

        [Required]
        public String Name { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        [MinLength(8)]
        public string Password { get; set; }
    }

    public class LoginDto
    {
        [Required]
        [EmailAddress]
        public  string Email { get; set; }
        [Required]
        public string Password { get; set; }

    }

    public class  AuthResponseDto
    {
        public int  UserId { get; set; }
        public String Name { get; set; }

        public string Email { get; set; }

        public  string Role { get; set; }
        public string Token{ get; set; }
    }
}
