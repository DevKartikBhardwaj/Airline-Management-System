using DAL.Entities;
using Shared.Dto;
using System;
using System.Collections.Generic;
using System.Text;

namespace BAL.Mappers
{
    public static class FlightMapper
    {
        extension(FlightDto flightDto)
        {
            public Flight ToEntity()
            {
                return new Flight
                {
                    FlightNumber=flightDto.FlightNumber,
                    Source=flightDto.Source,
                    Destination=flightDto.Destination,
                    DepartureTime=flightDto.DepartureTime,
                    ArrivalTime=flightDto.ArrivalTime,
                    Price=flightDto.Price,
                    TotalSeats=flightDto.TotalSeats,
                    AvailableSeats=flightDto.AvailableSeats
                };
            }
        }
    }
}
