using DAL.Data;
using DAL.Entities;
using DAL.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DAL.Repositories
{
    public class UserRepository:IUserRepository
    {
        private readonly DatabaseContext _dbContext;
        public UserRepository()
        {
            _dbContext = new DatabaseContext();
        }
        public async Task AddAsync(User user)
        {
            await _dbContext.Users.AddAsync(user);
        }

        public void Delete(User user)
        {
            _dbContext.Users.Remove(user);
        }

        public void Update(User user)
        {
            _dbContext.Users.Update(user);
        }

        public async Task<List<User>> FetchAll()
        {
            return await _dbContext.Users.ToListAsync();
        }

        public async Task<User?>FetchById(Guid id)
        {
            return await _dbContext.Users.FindAsync(id);
        }

        public async Task SaveAsync()
        {
           await _dbContext.SaveChangesAsync();
        }

        //extra repos
    }
}
