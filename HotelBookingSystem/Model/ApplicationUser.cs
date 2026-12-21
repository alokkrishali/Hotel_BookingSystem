using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace HotelBookingSystem.Model
{
    public class ApplicationUser : IdentityUser
    {
        [Required, MaxLength(120)]
        public string FullName { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

        // Navigation property: one user can have many bookings
        public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
    }
}
