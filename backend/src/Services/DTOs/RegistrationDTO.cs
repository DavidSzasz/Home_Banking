using System.ComponentModel.DataAnnotations;

namespace Services.DTOs
{
    public class RegisterDTO
    {
        [Required]
        [MaxLength(200)]
        public string Username { get; set; }

        [Required]
        [MinLength(8)]
        public string Password { get; set; }

        [Required]
        [MaxLength(200)]
        public string FullName { get; set; }

        [Required]
        public DateOnly BirthDate { get; set; }

        [Required]
        [MaxLength(150)]
        public string BirthAddress { get; set; }

        [Required]
        [MaxLength(150)]
        public string Nationality { get; set; }

        [Required]
        [MaxLength(200)]
        public string MotherName { get; set; }
    }
}