using DAL.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.Interfaces
{
    public interface IFlightRepository
    {
        public Task AddAsync(Flight flight);

        public void Update(Flight flight);

        public void Delete(Flight flight);
        public Task<List<Flight>> GetAll();

        public Task SaveAsync();
    }
}
