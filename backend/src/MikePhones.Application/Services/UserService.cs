using MikePhones.Application.DTOs.Users;
using MikePhones.Application.Interfaces.Repositories;
using MikePhones.Application.Interfaces.Security;
using MikePhones.Application.Interfaces.Services;
using MikePhones.Application.Security;
using MikePhones.Domain.Entities;
using MikePhones.Domain.Enums;

namespace MikePhones.Application.Services;

public class UserService(
    IUserRepository userRepository,
    IJwtTokenGenerator tokenGenerator) : IUserService
{
    public async Task<AuthResponseDto> RegisterAsync(RegisterUserRequestDto request, CancellationToken cancellationToken = default)
    {
        var existingUser = await userRepository.GetByEmailAsync(request.Email.Trim(), cancellationToken);
        if (existingUser is not null)
        {
            throw new InvalidOperationException("User with this email already exists.");
        }

        if (!Enum.TryParse<UserRole>(request.Role, true, out var role))
        {
            role = UserRole.Customer;
        }

        var user = new User
        {
            FullName = request.FullName.Trim(),
            Email = request.Email.Trim().ToLowerInvariant(),
            PasswordHash = PasswordHasher.Hash(request.Password),
            Role = role,
            IsActive = true
        };

        await userRepository.AddAsync(user, cancellationToken);

        return BuildAuthResponse(user);
    }

    public async Task<AuthResponseDto?> LoginAsync(LoginRequestDto request, CancellationToken cancellationToken = default)
    {
        var user = await userRepository.GetByEmailAsync(request.Email.Trim().ToLowerInvariant(), cancellationToken);
        if (user is null || !user.IsActive)
        {
            return null;
        }

        var passwordValid = PasswordHasher.Verify(request.Password, user.PasswordHash);
        if (!passwordValid)
        {
            return null;
        }

        return BuildAuthResponse(user);
    }

    public async Task<IReadOnlyList<UserDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var users = await userRepository.GetAllAsync(cancellationToken);
        return users.Select(MapUser).ToList();
    }

    private AuthResponseDto BuildAuthResponse(User user) =>
        new()
        {
            Token = tokenGenerator.GenerateToken(user),
            ExpiresAtUtc = tokenGenerator.GetExpiryUtc(),
            User = MapUser(user)
        };

    private static UserDto MapUser(User user) =>
        new()
        {
            Id = user.Id,
            FullName = user.FullName,
            Email = user.Email,
            Role = user.Role.ToString(),
            IsActive = user.IsActive
        };
}
