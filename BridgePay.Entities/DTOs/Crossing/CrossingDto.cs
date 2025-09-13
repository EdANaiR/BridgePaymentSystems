using BridgePay.Entities.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BridgePay.Entities.DTOs.Crossing
{
    public class CrossingDto
    {
        public int Id { get; set; }
        public DateTime CrossingDate { get; set; }
        public decimal Amount { get; set; }
        public CrossingStatus Status { get; set; }
        public string StatusName { get; set; }
        public string Notes { get; set; }

        // Bridge Info
        public string BridgeName { get; set; }
        public string BridgeLocation { get; set; }

        // Vehicle Info
        public string VehiclePlate { get; set; }
        public string VehicleBrand { get; set; }
        public string VehicleModel { get; set; }

        // Tag Info
        public string TagNumber { get; set; }
        public string TagTypeName { get; set; }

    }
}
