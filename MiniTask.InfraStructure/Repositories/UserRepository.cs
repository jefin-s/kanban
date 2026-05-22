using Microsoft.EntityFrameworkCore;
using MiniTask.Application.Interfaces;
using MiniTask.Domain.Entities;
using MiniTask.InfraStructure.Data;
using System.Net;

public class UserRepository : IusersRepository
{
    private readonly AppDbContext _context;

    public UserRepository(
        AppDbContext context)
    {
        _context = context;
    }

    public async Task<Users> GetByEmailAsync(
        string email)
    {
        return await _context.Users
            .FirstOrDefaultAsync(
                x => x.Email == email);
    }

    public async Task AddAsync(Users user)
    {
        await _context.Users.AddAsync(user);

        await _context.SaveChangesAsync();
    }
}