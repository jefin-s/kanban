using MiniTask.Domain.Entities;

public interface IJwtService
{
    string GenerateToken(Users user);
}