using System.ComponentModel.DataAnnotations;

namespace HotelBookingSystem.Model
{
    public class Hotel
    {
        public int Id { get; set; }

        [Required, MaxLength(150)]
        public string Name { get; set; } = string.Empty;

        [Required, MaxLength(100)]
        public string City { get; set; } = string.Empty;

        [MaxLength(250)]
        public string Address { get; set; } = string.Empty;

        [MaxLength(1000)]
        public string? Description { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

        // Navigation property: one hotel has many rooms
        public ICollection<Room> Rooms { get; set; } = new List<Room>();
    }
}
