using BAL.Mappers;
using DAL.Interfaces;
using DAL.Repositories;
using Shared.Dto;
using Shared.Results;

namespace BAL.Services
{
    public class AdminService
    {
        private readonly IFlightRepository _flightRepo;

        public AdminService()
        {
            _flightRepo = new FlightRepository();
        }
        public async Task<Result<FlightDto>> AddFlight(FlightDto flightDto)
        {
            Result<FlightDto> result = new();
            try
            {
                await _flightRepo.AddAsync(flightDto.ToEntity());
                await _flightRepo.SaveAsync();
            }
            catch (Exception)
            {
                result.HasError = true;
                result.ErrorMessage = "Error! Unable to add flight";
            }
            return result;
        }


        public async Task<Result<FlightDto>> UpdateFlight(FlightDto flightDto)
        {
            Result<FlightDto> result = new();
            try
            {
                _flightRepo.Update(flightDto.ToEntity());
                await _flightRepo.SaveAsync();
            }
            catch (Exception)
            {
                result.HasError = true;
                result.ErrorMessage = "Error! Unable to add flight";
            }
            return result;
        }
    }
}
