using FleetManagement.Models.Enums;
using System.ComponentModel.DataAnnotations;

namespace FleetManagement.Models.Entities
{
    public class Customer
    {
        public int ID { get; set; }
        [Required, MaxLength(255)]
        public string Name { get; set; } = default!;
        [Required, EmailAddress, MaxLength(255)]
        public string? Email { get; set; } = default!;
        [Required, Phone, MaxLength(10)]
        public string Phone { get; set; } = default!;
        [Required, MaxLength(255)]
        public string Address { get; set; } = default!;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public CustomerStatus Status { get; set; } = CustomerStatus.Active;

    }
}
