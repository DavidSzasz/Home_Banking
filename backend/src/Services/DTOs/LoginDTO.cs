using System.ComponentModel.DataAnnotations;

namespace Services.DTOs
{
    public class LoginDTO
    {
        [MaxLength(200)]
        public string Username { get; set; }

        [MaxLength(150)]
        public string Email { get; set; }

        [Required]
        [MinLength(8)]
        public string Password { get; set; }

        [Required]
        [MinLength(6)]
        public string SixDigitCode { get; set; }
    }
}
