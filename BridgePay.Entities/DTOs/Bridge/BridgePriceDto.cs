using BridgePay.Entities.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BridgePay.Entities.DTOs.Bridge
{
    public class BridgePriceDto
    {

        public int Id { get; set; }
        public decimal Price { get; set; }
        public VehicleType VehicleType { get; set; }
        public string VehicleTypeName { get; set; }
        public DateTime EffectiveDate { get; set; }
        public bool IsActive { get; set; }

    }
}
