

using Shared.Enums;

namespace Shared.Dto
{
    public class BookingDto
    {
        public int SeatNumber { get; set; }
        public DateTime BookingDate { get; set; }
        public BookingStatus Status { get; set; }
       
        public FlightDto Flight { get; set; }
        public UserDto User { get; set; }
    }
}
