using TaskFlow.Domain.Exceptions;

namespace TaskFlow.Domain.Entities;

/// <summary>
/// Representa um usuário autenticável da plataforma, dono de projetos e tarefas.
/// </summary>
public class User
{
    public Guid Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public string PasswordHash { get; private set; } = string.Empty;
    public DateTime CreatedAt { get; private set; }

    private readonly List<Project> _projects = new();
    public IReadOnlyCollection<Project> Projects => _projects.AsReadOnly();

    // Construtor exigido pelo EF Core.
    private User()
    {
    }

    public User(string name, string email, string passwordHash)
    {
        SetName(name);
        SetEmail(email);

        if (string.IsNullOrWhiteSpace(passwordHash))
            throw new DomainException("O hash da senha não pode ser vazio.");

        Id = Guid.NewGuid();
        PasswordHash = passwordHash;
        CreatedAt = DateTime.UtcNow;
    }

    public void SetName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("O nome do usuário não pode ser vazio.");

        Name = name.Trim();
    }

    public void SetEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email) || !email.Contains('@'))
            throw new DomainException("O e-mail informado é inválido.");

        Email = email.Trim().ToLowerInvariant();
    }
}
