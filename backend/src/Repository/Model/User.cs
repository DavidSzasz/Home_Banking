using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace Repository.Model
{
    [Index(nameof(Username), IsUnique = true)]
    public class User
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(200)]
        public string Username { get; set; }

        [Required]
        [MaxLength(255)]
        public string PasswordHash { get; set; }
        public string? TwoFactorSecret { get; set; }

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

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
        public bool IsDeleted { get; set; } = false;
        public DateTime? DeletedAt { get; set; }

        public ICollection<Account> Accounts { get; set; } = new List<Account>();
        public ICollection<ResidentialAddress> ResidentialAddresses { get; set; } = new List<ResidentialAddress>();
        public ICollection<Phone> Phones { get; set; } = new List<Phone>();
        public ICollection<Email> Emails { get; set; } = new List<Email>();
        public ICollection<OfficialDocument> OfficialDocuments { get; set; } = new List<OfficialDocument>();
    }
}
