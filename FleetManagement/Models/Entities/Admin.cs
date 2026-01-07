
using FleetManagement.Models.Enums;
using System;
using System.ComponentModel.DataAnnotations;

namespace FleetManagement.Models.Entities
{
    public class Admin
    {
        public int Id { get; set; }

        [Required, MaxLength(255)]
        public string Name { get; set; } = default!;

        [Required, EmailAddress, MaxLength(255)]
        public string Email { get; set; } = default!;

        // If you keep Role as text, limit the column size
        [Required, MaxLength(50)]
        public AdminRole Role { get; set; } = AdminRole.Admin;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Optional, but handy for soft-deactivation
        public bool IsActive { get; set; } = true;
    }
}
