

namespace Shared.Dto
{
    public class FlightDto
    {
        public int FlightNumber { get; set; }
        public string? Source { get; set; }
        public string? Destination { get; set; }
        public DateTime DepartureTime { get; set; }
        public DateTime ArrivalTime { get; set; }
        public double Price { get; set; }
        public int TotalSeats { get; set; }
        public int AvailableSeats { get; set; }
        
        //public List<BookingDto> Bookings { get; set; }
    }
}
