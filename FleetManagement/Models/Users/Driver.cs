
using FleetManagement.Models.Enums;
using System;
using System.ComponentModel.DataAnnotations;

namespace FleetManagement.Models.Entities
{
    public class Driver
    {
        public int Id { get; set; }

        [Required, MaxLength(255)]
        public string Name { get; set; } = default!;

        [Required, MaxLength(255)]
        public string LicenseNumber { get; set; } = default!;

        // If you want exactly 10 digits (e.g., Indian numbers), use Regex:
        // Allows only 10 digits; adjust pattern to your needs.
        [Required, MaxLength(15)]
        [RegularExpression(@"^\d{10}$", ErrorMessage = "Phone number must be exactly 10 digits.")]
        public string PhoneNumber { get; set; } = default!;

        // Prefer enum for status to avoid invalid text values
        [Required]
        public DriverStatus Status { get; set; } = DriverStatus.Active;

        // Use DateTime for dates. DataType attribute for UI hints.
        [DataType(DataType.Date)]
        public DateTime HiredDate { get; set; } = DateTime.UtcNow;
    }
}
