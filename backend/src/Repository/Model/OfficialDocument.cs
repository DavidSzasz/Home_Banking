using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.Model
{
    [Index(nameof(IdentityCard), nameof(AddressCard), nameof(TaxIdentificationNumber), IsUnique = true)]
    public class OfficialDocument
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(150)]
        public string IdentityCard { get; set; }

        [MaxLength(150)]
        public string? Passport { get; set; }

        [Required]
        [MaxLength(150)]
        public string AddressCard { get; set; }

        [Required]
        [MaxLength(150)]
        public string TaxIdentificationNumber { get; set; }

        [Required]
        public int UserId { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
        public bool IsDeleted { get; set; } = false;
        public DateTime? DeletedAt { get; set; }

        public User User { get; set; }
    }
}
