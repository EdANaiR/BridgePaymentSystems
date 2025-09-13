using BridgePay.Entities.Abstract;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BridgePay.Entities.Concrete
{
    public class Payment : BaseEntity
    {
        public decimal Amount { get; set; }

        [Required]
        public PaymentType PaymentType { get; set; }

        [Required]
        public PaymentStatus Status { get; set; }

        public DateTime PaymentDate { get; set; } = DateTime.Now;

        [MaxLength(100)]
        public string TransactionId { get; set; } // Ödeme sağlayıcısından gelen ID

        [MaxLength(500)]
        public string Description { get; set; }

        // Foreign Keys
        public int UserId { get; set; }

        // Navigation Properties
        public virtual User User { get; set; }
    }

    public enum PaymentType
    {
        CreditCard = 1,     // Kredi Kartı
        DebitCard = 2,      // Banka Kartı
        BankTransfer = 3,   // Havale/EFT
        Cash = 4            // Nakit
    }

    public enum PaymentStatus
    {
        Pending = 1,        // Beklemede
        Success = 2,        // Başarılı
        Failed = 3,         // Başarısız
        Cancelled = 4       // İptal edildi
    }
}
