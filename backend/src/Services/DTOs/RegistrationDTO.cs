using System.ComponentModel.DataAnnotations;

namespace Services.DTOs
{
    public class RegistrationDTO
    {
        //User
        [Required]
        [MaxLength(200)]
        public string Username { get; set; }

        [Required]
        [MinLength(8)]

        public string Password { get; set; }
        [Required]
        [MaxLength(200)]
        public string Fullname { get; set; }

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
        public string Mothername { get; set; }


        //Email
        [Required]
        [MaxLength(150)]
        public string EmailAddress { get; set; }


        ////OfficialDocument
        //[Required]
        //[MaxLength(150)]
        //public string IdentityCard { get; set; }

        //[MaxLength(150)]
        //public string? Passport { get; set; }

        //[Required]
        //[MaxLength(150)]
        //public string AddressCard { get; set; }

        //[Required]
        //[MaxLength(10)]
        //public string TaxIdentificationNumber { get; set; }


        ////Phone
        //[Required]
        //[MaxLength(150)]
        //public string PhoneNumber { get; set; }


        ////ResidentialAddress
        //[Required]
        //[MaxLength(150)]
        //public string PermanentAddress { get; set; }

        //[MaxLength(150)]
        //public string? TemporaryAddress { get; set; }
    }
}