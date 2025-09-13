using BridgePay.Entities.Abstract;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BridgePay.Entities.Concrete
{
    public class Vehicle : BaseEntity
    {
        [Required]
        [MaxLength(20)]
        public string PlateNumber { get; set; }

        [Required]
        [MaxLength(50)]
        public string Brand { get; set; }

        [Required]
        [MaxLength(50)]
        public string Model { get; set; }

        public int Year { get; set; }

        [Required]
        public VehicleType VehicleType { get; set; }

        public bool IsActive { get; set; } = true;

        // Foreign Keys
        public int UserId { get; set; }

        // Navigation Properties
        public virtual User User { get; set; }
        public virtual ICollection<Tag> Tags { get; set; }
        public virtual ICollection<Crossing> Crossings { get; set; }
    }

    public enum VehicleType
    {
        Car = 1,      // Otomobil
        Minibus = 2,  // Minibüs
        Bus = 3,      // Otobüs
        Truck = 4,    // Kamyon
        Motorcycle = 5 // Motosiklet
    }
}
