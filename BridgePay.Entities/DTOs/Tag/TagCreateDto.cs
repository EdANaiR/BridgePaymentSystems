using BridgePay.Entities.Concrete;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BridgePay.Entities.DTOs.Tag
{
    public class TagCreateDto
    {
        [Required]
        [MaxLength(20)]
        public string TagNumber { get; set; }

        [Required]
        public TagType TagType { get; set; }

        public int? VehicleId { get; set; }
    }
}
