using DAL.Data;
using DAL.Entities;
using DAL.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DAL.Repositories
{
    public class FlightRepository:IFlightRepository
    {
        private readonly DatabaseContext _dbContext;
        public FlightRepository()
        {
            _dbContext = new DatabaseContext();
        }

        public async Task AddAsync(Flight flight)
        {
            await _dbContext.Flights.AddAsync(flight);
        }

        public void Update(Flight flight)
        {
            _dbContext.Flights.Update(flight);
        }

        public void Delete(Flight flight)
        {
            _dbContext.Flights.Remove(flight);
        }

        public async Task<List<Flight>> GetAll()
        {
            return await _dbContext.Flights.ToListAsync();
        }

        public async Task SaveAsync()
        {
            await _dbContext.SaveChangesAsync();
        }

        //view all passengers booking
        //view the passenger list of a specific flight
    }
}
