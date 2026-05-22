

using MiniTask.Domain.Entities;

namespace MiniTask.Application.Interfaces
{
    public  interface IusersRepository
    {
        Task<Users> GetByEmailAsync(string email);

        Task AddAsync(Users user);
    }
}
