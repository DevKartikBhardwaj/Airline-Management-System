using Shared.Enums;

namespace DAL.Entities
{
    public class Booking
    {
        public Guid Id { get; set; }
        public int SeatNumber { get; set; }
        public DateTime BookingDate { get; set; }
        public BookingStatus Status { get; set; }
        public User User { get; set; }
        public Guid UserId { get; set; }

        public Flight Flight { get; set; }
        public Guid FlightId { get; set; }
    }
}
