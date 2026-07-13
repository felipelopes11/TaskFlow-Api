using TaskFlow.Domain.Exceptions;

namespace TaskFlow.Domain.Entities;

/// <summary>
/// Representa um projeto que agrupa tarefas e pertence a um usuário.
/// </summary>
public class Project
{
    public Guid Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public DateTime CreatedAt { get; private set; }

    public Guid UserId { get; private set; }
    public User? User { get; private set; }

    private readonly List<TaskItem> _tasks = new();
    public IReadOnlyCollection<TaskItem> Tasks => _tasks.AsReadOnly();

    // Construtor exigido pelo EF Core.
    private Project()
    {
    }

    public Project(string name, string? description, Guid userId)
    {
        if (userId == Guid.Empty)
            throw new DomainException("O projeto precisa estar associado a um usuário válido.");

        SetName(name);
        Description = description?.Trim();

        Id = Guid.NewGuid();
        UserId = userId;
        CreatedAt = DateTime.UtcNow;
    }

    public void SetName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("O nome do projeto não pode ser vazio.");

        if (name.Trim().Length > 150)
            throw new DomainException("O nome do projeto não pode ter mais de 150 caracteres.");

        Name = name.Trim();
    }

    public void Update(string name, string? description)
    {
        SetName(name);
        Description = description?.Trim();
    }
}
