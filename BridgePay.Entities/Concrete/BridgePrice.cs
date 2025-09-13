using BridgePay.Entities.Abstract;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BridgePay.Entities.Concrete
{
    public class BridgePrice : BaseEntity
    {

        public decimal Price { get; set; }

        [Required]
        public VehicleType VehicleType { get; set; }

        public DateTime EffectiveDate { get; set; } = DateTime.Now;

        public bool IsActive { get; set; } = true;

        // Foreign Keys
        public int BridgeId { get; set; }

        // Navigation Properties
        public virtual Bridge Bridge { get; set; }
    }
}
