using BridgePay.Entities.Abstract;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BridgePay.Entities.Concrete
{
    public class Tag : BaseEntity
    {


        [Required]
        [MaxLength(20)]
        public string TagNumber { get; set; }

        [Required]
        public TagType TagType { get; set; }

        public decimal Balance { get; set; } = 0;

        public bool IsActive { get; set; } = true;

        public DateTime? ActivationDate { get; set; }

        // Foreign Keys
        public int UserId { get; set; }
        public int? VehicleId { get; set; }

        // Navigation Properties
        public virtual User User { get; set; }
        public virtual Vehicle Vehicle { get; set; }
        public virtual ICollection<Crossing> Crossings { get; set; }
        public virtual ICollection<Transaction> Transactions { get; set; }
    }

    public enum TagType
    {
        HGS = 1,  // Hızlı Geçiş Sistemi
        OGS = 2   // Otomatik Geçiş Sistemi
    }
}
