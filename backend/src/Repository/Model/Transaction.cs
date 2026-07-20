using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.Model
{
    public enum Currency
    {
        HUF,
        EUR,
        USD
    }

    public enum TransactionType
    {
        TRANSFER,
        DEPOSIT,
        WITHDRAWAL
    }
    public enum transaction_status
    {
        PENDING,
        SUCCESS,
        FAILED
    }
    public class Transaction
    {
        public int Id { get; set; }

        [Required]
        public TransactionType TransactionType { get; set; }

        [Required]
        [Column(TypeName = "decimal(15,2)")]
        public decimal Amount { get; set; }

        [Required]
        public Currency Currency { get; set; } = Currency.HUF;

        [Column(TypeName = "decimal(15,2)")]
        public decimal Cost { get; set; } = 0.00m;

        public DateTime? BookedAt { get; set; }

        [Required]
        public transaction_status Status { get; set; } = transaction_status.PENDING;

        public int? ReceiverAccountId { get; set; }
        public int? SenderAccountId { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
        public bool IsDeleted { get; set; } = false;
        public DateTime? DeletedAt { get; set; }

        public Account? ReceiverAccount { get; set; }
        public Account? SenderAccount { get; set; }

    }
}
