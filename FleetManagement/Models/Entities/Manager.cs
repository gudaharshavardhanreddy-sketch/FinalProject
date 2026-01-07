
using FleetManagement.Models.Enums;
using System;
using System.ComponentModel.DataAnnotations;

namespace FleetManagement.Models.Entities
{
    public class Manager
    {
        public int Id { get; set; }

        [Required, MaxLength(255)]
        public string Name { get; set; } = default!;

        [Required, EmailAddress, MaxLength(255)]
        public string Email { get; set; } = default!;

        // Enforce exactly 10 digits (e.g., Indian mobile numbers)
        [Required, MaxLength(10)]
        [RegularExpression(@"^\d{10}$", ErrorMessage = "Phone number must be exactly 10 digits.")]
        public string PhoneNumber { get; set; } = default!;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Optional but common for user-like entities
        public ManagerRole Role { get; set; } = ManagerRole.Operations;
    }
}
