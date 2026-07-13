using Moq;
using TaskFlow.Application.Common;
using TaskFlow.Application.DTOs.Auth;
using TaskFlow.Application.Interfaces;
using TaskFlow.Application.Services;
using TaskFlow.Domain.Entities;

namespace TaskFlow.Tests.Services;

public class AuthServiceTests
{
    private readonly Mock<IUserRepository> _userRepositoryMock = new();
    private readonly Mock<IPasswordHasher> _passwordHasherMock = new();
    private readonly Mock<IJwtTokenGenerator> _jwtTokenGeneratorMock = new();
    private readonly AuthService _sut;

    public AuthServiceTests()
    {
        _sut = new AuthService(
            _userRepositoryMock.Object,
            _passwordHasherMock.Object,
            _jwtTokenGeneratorMock.Object);
    }

    [Fact]
    public async Task RegisterAsync_ComEmailJaCadastrado_DeveRetornarFalhaDeConflito()
    {
        var request = new RegisterRequest("Felipe", "felipe@example.com", "senha123");
        _userRepositoryMock
            .Setup(r => r.ExistsByEmailAsync(request.Email, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        var result = await _sut.RegisterAsync(request);

        Assert.False(result.Succeeded);
        Assert.Equal(ResultErrorType.Conflict, result.ErrorType);
        _userRepositoryMock.Verify(r => r.AddAsync(It.IsAny<User>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task RegisterAsync_ComEmailDisponivel_DeveCriarUsuarioERetornarToken()
    {
        var request = new RegisterRequest("Felipe", "felipe@example.com", "senha123");

        _userRepositoryMock
            .Setup(r => r.ExistsByEmailAsync(request.Email, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);
        _passwordHasherMock
            .Setup(h => h.Hash(request.Password))
            .Returns("hash-fake");
        _jwtTokenGeneratorMock
            .Setup(j => j.GenerateToken(It.IsAny<User>()))
            .Returns(("token-fake", DateTime.UtcNow.AddHours(1)));

        var result = await _sut.RegisterAsync(request);

        Assert.True(result.Succeeded);
        Assert.Equal("felipe@example.com", result.Value!.Email);
        Assert.Equal("token-fake", result.Value.Token);
        _userRepositoryMock.Verify(r => r.AddAsync(It.IsAny<User>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task LoginAsync_ComUsuarioInexistente_DeveRetornarFalhaDeNaoAutorizado()
    {
        var request = new LoginRequest("naoexiste@example.com", "senha123");
        _userRepositoryMock
            .Setup(r => r.GetByEmailAsync(request.Email, It.IsAny<CancellationToken>()))
            .ReturnsAsync((User?)null);

        var result = await _sut.LoginAsync(request);

        Assert.False(result.Succeeded);
        Assert.Equal(ResultErrorType.Unauthorized, result.ErrorType);
    }

    [Fact]
    public async Task LoginAsync_ComSenhaIncorreta_DeveRetornarFalhaDeNaoAutorizado()
    {
        var request = new LoginRequest("felipe@example.com", "senhaErrada");
        var user = new User("Felipe", request.Email, "hash-correto");

        _userRepositoryMock
            .Setup(r => r.GetByEmailAsync(request.Email, It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);
        _passwordHasherMock
            .Setup(h => h.Verify(request.Password, user.PasswordHash))
            .Returns(false);

        var result = await _sut.LoginAsync(request);

        Assert.False(result.Succeeded);
        Assert.Equal(ResultErrorType.Unauthorized, result.ErrorType);
    }

    [Fact]
    public async Task LoginAsync_ComCredenciaisValidas_DeveRetornarToken()
    {
        var request = new LoginRequest("felipe@example.com", "senhaCorreta");
        var user = new User("Felipe", request.Email, "hash-correto");

        _userRepositoryMock
            .Setup(r => r.GetByEmailAsync(request.Email, It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);
        _passwordHasherMock
            .Setup(h => h.Verify(request.Password, user.PasswordHash))
            .Returns(true);
        _jwtTokenGeneratorMock
            .Setup(j => j.GenerateToken(user))
            .Returns(("token-valido", DateTime.UtcNow.AddHours(1)));

        var result = await _sut.LoginAsync(request);

        Assert.True(result.Succeeded);
        Assert.Equal("token-valido", result.Value!.Token);
    }
}
