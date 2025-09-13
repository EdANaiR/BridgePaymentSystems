using BridgePay.Entities.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BridgePay.Entities.DTOs.Tag
{
    public class TagDto
    {
        public int Id { get; set; }
        public string TagNumber { get; set; }
        public TagType TagType { get; set; }
        public string TagTypeName { get; set; }
        public decimal Balance { get; set; }
        public bool IsActive { get; set; }
        public DateTime? ActivationDate { get; set; }
        public DateTime CreatedDate { get; set; }

        // Vehicle Info
        public int? VehicleId { get; set; }
        public string VehiclePlate { get; set; }

    }
}
