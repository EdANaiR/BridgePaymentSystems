using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BridgePay.Entities.DTOs.Crossing
{
    public class CrossingCreateDto
    {
        [Required]
        public int VehicleId { get; set; }

        [Required]
        public int TagId { get; set; }

        [Required]
        public int BridgeId { get; set; }

        public string Notes { get; set; }

    }
}
