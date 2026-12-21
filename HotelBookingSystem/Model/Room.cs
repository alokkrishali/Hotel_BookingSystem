using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HotelBookingSystem.Model
{
    public enum RoomType
    {
        Standard = 1,
        Deluxe = 2,
        Suite = 3
    }

    public class Room
    {
        public int Id { get; set; }

        public int HotelId { get; set; }
        public Hotel Hotel { get; set; } = null!;

        [Required, MaxLength(30)]
        public string RoomNumber { get; set; } = string.Empty;

        public RoomType RoomType { get; set; } = RoomType.Standard;

        [Column(TypeName = "decimal(18,2)")]
        public decimal PricePerNight { get; set; }

        [Range(1, 20)]
        public int Capacity { get; set; } = 2;

        // False when a room is out of service/maintenance (date availability is checked via Bookings)
        public bool IsAvailable { get; set; } = true;

        // Navigation property: one room can have many bookings over time
        public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
    }
}
