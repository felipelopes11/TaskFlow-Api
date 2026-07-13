using TaskFlow.Application.Common;
using TaskFlow.Application.DTOs.Auth;
using TaskFlow.Application.Interfaces;
using TaskFlow.Domain.Entities;

namespace TaskFlow.Application.Services;

public class AuthService
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtTokenGenerator _jwtTokenGenerator;

    public AuthService(
        IUserRepository userRepository,
        IPasswordHasher passwordHasher,
        IJwtTokenGenerator jwtTokenGenerator)
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
        _jwtTokenGenerator = jwtTokenGenerator;
    }

    public async Task<Result<AuthResponse>> RegisterAsync(
        RegisterRequest request,
        CancellationToken cancellationToken = default)
    {
        var emailInUse = await _userRepository.ExistsByEmailAsync(request.Email, cancellationToken);
        if (emailInUse)
            return Result<AuthResponse>.Failure("Já existe um usuário cadastrado com este e-mail.", ResultErrorType.Conflict);

        var passwordHash = _passwordHasher.Hash(request.Password);
        var user = new User(request.Name, request.Email, passwordHash);

        await _userRepository.AddAsync(user, cancellationToken);

        var (token, expiresAt) = _jwtTokenGenerator.GenerateToken(user);
        return Result<AuthResponse>.Success(new AuthResponse(user.Id, user.Name, user.Email, token, expiresAt));
    }

    public async Task<Result<AuthResponse>> LoginAsync(
        LoginRequest request,
        CancellationToken cancellationToken = default)
    {
        var user = await _userRepository.GetByEmailAsync(request.Email, cancellationToken);
        if (user is null || !_passwordHasher.Verify(request.Password, user.PasswordHash))
            return Result<AuthResponse>.Failure("E-mail ou senha inválidos.", ResultErrorType.Unauthorized);

        var (token, expiresAt) = _jwtTokenGenerator.GenerateToken(user);
        return Result<AuthResponse>.Success(new AuthResponse(user.Id, user.Name, user.Email, token, expiresAt));
    }
}
