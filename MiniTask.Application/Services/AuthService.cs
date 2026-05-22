using MiniTask.Application.Common.Interfaces;
using MiniTask.Application.Interfaces;
using MiniTask.Domain.Entities;

public class AuthService : IAuthService
{
    private readonly IusersRepository _repository;

    private readonly IJwtService _jwtService;

    private readonly IPasswordHasher _passwordHasher;

    public AuthService(
        IusersRepository repository,
        IJwtService jwtService,
        IPasswordHasher passwordHasher)
    {
        _repository = repository;

        _jwtService = jwtService;

        _passwordHasher = passwordHasher;
    }

    public async Task RegisterAsync(
        RegisterDto dto)
    {
        var existingUser =
            await _repository.GetByEmailAsync(
                dto.Email);

        if (existingUser != null)
        {
            throw new Exception(
                "Email already exists");
        }

        var user = new Users
        {
            Name = dto.Name,

            Email = dto.Email,

            PasswordHash =
                _passwordHasher.HashPassword(
                    dto.Password)
        };

        await _repository.AddAsync(user);
    }

    public async Task<string> LoginAsync(
        LoginDto dto)
    {
        var user =
            await _repository.GetByEmailAsync(
                dto.Email);

        if (user == null)
        {
            throw new Exception(
                "Invalid email");
        }

        bool isPasswordValid =
            _passwordHasher.VerifyPassword(
                dto.Password,
                user.PasswordHash);

        if (!isPasswordValid)
        {
            throw new Exception(
                "Invalid password");
        }

        return _jwtService.GenerateToken(user);
    }
}