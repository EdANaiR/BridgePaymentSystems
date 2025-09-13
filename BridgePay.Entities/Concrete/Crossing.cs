using BridgePay.Entities.Abstract;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BridgePay.Entities.Concrete
{
    public class Crossing : BaseEntity
    {
        public DateTime CrossingDate { get; set; } = DateTime.Now;

        public decimal Amount { get; set; }

        [Required]
        public CrossingStatus Status { get; set; }

        [MaxLength(500)]
        public string Notes { get; set; }

        // Foreign Keys
        public int UserId { get; set; }
        public int VehicleId { get; set; }
        public int TagId { get; set; }
        public int BridgeId { get; set; }

        // Navigation Properties
        public virtual User User { get; set; }
        public virtual Vehicle Vehicle { get; set; }
        public virtual Tag Tag { get; set; }
        public virtual Bridge Bridge { get; set; }
    }

    public enum CrossingStatus
    {
        Success = 1,        // Başarılı
        Failed = 2,         // Başarısız
        InsufficientBalance = 3, // Yetersiz bakiye
        Pending = 4         // Beklemede
    }
}
