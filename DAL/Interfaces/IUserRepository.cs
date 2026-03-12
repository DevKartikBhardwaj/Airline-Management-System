
using DAL.Entities;
using Microsoft.EntityFrameworkCore;

namespace DAL.Interfaces
{
    public interface IUserRepository
    {
        public Task AddAsync(User user);
        public void Delete(User user);
        public void Update(User user);

        public Task<List<User>> FetchAll();

        public Task<User?> FetchById(Guid id);

        public Task SaveAsync();

        //extra repos
    }
}
