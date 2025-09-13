using BridgePay.Entities.Abstract;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BridgePay.Entities.Concrete
{
    public class Transaction : BaseEntity
    {


        public decimal Amount { get; set; }

        [Required]
        public TransactionType TransactionType { get; set; }

        [MaxLength(500)]
        public string Description { get; set; }

        public DateTime TransactionDate { get; set; } = DateTime.Now;

        // Foreign Keys
        public int UserId { get; set; }
        public int? TagId { get; set; } // Tag işlemleri için
        public int? CrossingId { get; set; } // Geçiş işlemleri için
        public int? PaymentId { get; set; } // Ödeme işlemleri için

        // Navigation Properties
        public virtual User User { get; set; }
        public virtual Tag Tag { get; set; }
        public virtual Crossing Crossing { get; set; }
        public virtual Payment Payment { get; set; }
    }

    public enum TransactionType
    {
        BalanceLoad = 1,    // Bakiye yükleme
        CrossingPayment = 2, // Geçiş ödemesi
        Refund = 3,         // İade
        Penalty = 4         // Ceza
    }


}
