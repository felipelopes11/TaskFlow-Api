using TaskFlow.Domain.Entities;

namespace TaskFlow.Application.Interfaces;

public interface IJwtTokenGenerator
{
    /// <summary>
    /// Gera um token JWT assinado para o usuário informado.
    /// </summary>
    /// <returns>O token e sua data de expiração em UTC.</returns>
    (string Token, DateTime ExpiresAtUtc) GenerateToken(User user);
}
