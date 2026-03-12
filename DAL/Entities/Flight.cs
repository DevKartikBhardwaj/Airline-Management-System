using Microsoft.Identity.Client;
using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.Entities
{
    public class Flight
    {
        public Guid Id { get; set; }
        public int FlightNumber { get; set; }
        public string? Source { get; set; }
        public string? Destination { get; set; }
        public DateTime DepartureTime { get; set; }
        public DateTime ArrivalTime { get; set; }
        public double Price { get; set; }
        public int TotalSeats { get; set; }
        public int AvailableSeats { get; set; }

        public List<Booking> Bookings { get; set; } = [];
    }
}
