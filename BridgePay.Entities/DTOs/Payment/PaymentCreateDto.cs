using BridgePay.Entities.Concrete;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BridgePay.Entities.DTOs.Payment
{
    public class PaymentCreateDto
    {
        [Required]
        [Range(10, 10000)]
        public decimal Amount { get; set; }

        [Required]
        public PaymentType PaymentType { get; set; }

        public string Description { get; set; }

    }
}
