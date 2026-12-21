using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HotelBookingSystem.Model
{
    public enum BookingStatus
    {
        Pending = 1,
        Confirmed = 2,
        Cancelled = 3,
        Completed = 4
    }

    public class Booking
    {
        public int Id { get; set; }

        // Links to ASP.NET Core Identity user (ApplicationUser / IdentityUser string key)
        [Required]
        public string UserId { get; set; } = string.Empty;
        public ApplicationUser User { get; set; } = null!;

        public int RoomId { get; set; }
        public Room Room { get; set; } = null!;

        public DateOnly CheckInDate { get; set; }
        public DateOnly CheckOutDate { get; set; }

        [Range(1, 20)]
        public int GuestsCount { get; set; } = 1;

        // Store computed total server-side (nights * Room.PricePerNight) rather than trusting client input
        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalPrice { get; set; }

        public BookingStatus Status { get; set; } = BookingStatus.Confirmed;

        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    }
}
