using TaskFlow.Domain.Enums;
using TaskFlow.Domain.Exceptions;

namespace TaskFlow.Domain.Entities;

/// <summary>
/// Representa uma tarefa pertencente a um projeto, com status, prioridade
/// e prazo opcional.
/// </summary>
public class TaskItem
{
    public Guid Id { get; private set; }
    public string Title { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public TaskFlowStatus Status { get; private set; }
    public TaskPriority Priority { get; private set; }
    public DateTime? DueDate { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? CompletedAt { get; private set; }

    public Guid ProjectId { get; private set; }
    public Project? Project { get; private set; }

    // Construtor exigido pelo EF Core.
    private TaskItem()
    {
    }

    public TaskItem(
        string title,
        string? description,
        TaskPriority priority,
        DateTime? dueDate,
        Guid projectId)
    {
        if (projectId == Guid.Empty)
            throw new DomainException("A tarefa precisa estar associada a um projeto válido.");

        SetTitle(title);
        Description = description?.Trim();
        Priority = priority;
        SetDueDate(dueDate);

        Id = Guid.NewGuid();
        ProjectId = projectId;
        Status = TaskFlowStatus.Todo;
        CreatedAt = DateTime.UtcNow;
    }

    public void SetTitle(string title)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new DomainException("O título da tarefa não pode ser vazio.");

        if (title.Trim().Length > 200)
            throw new DomainException("O título da tarefa não pode ter mais de 200 caracteres.");

        Title = title.Trim();
    }

    public void SetDueDate(DateTime? dueDate)
    {
        if (dueDate.HasValue && dueDate.Value.Date < DateTime.UtcNow.Date && Status != TaskFlowStatus.Done)
            throw new DomainException("A data de vencimento não pode estar no passado.");

        DueDate = dueDate;
    }

    public void UpdateDetails(string title, string? description, TaskPriority priority, DateTime? dueDate)
    {
        SetTitle(title);
        Description = description?.Trim();
        Priority = priority;
        SetDueDate(dueDate);
    }

    /// <summary>
    /// Aplica uma transição de status seguindo o fluxo Todo -> InProgress -> Done.
    /// Permite regressão (ex: Done -> InProgress) mas não pula etapas para frente
    /// (ex: Todo -> Done direto é bloqueado, exigindo passar por InProgress).
    /// </summary>
    public void ChangeStatus(TaskFlowStatus newStatus)
    {
        if (newStatus == Status)
            return;

        var isForwardSkip = Status == TaskFlowStatus.Todo && newStatus == TaskFlowStatus.Done;
        if (isForwardSkip)
            throw new DomainException(
                "Não é possível mover uma tarefa de 'Todo' diretamente para 'Done'. Ela deve passar por 'InProgress'.");

        Status = newStatus;
        CompletedAt = newStatus == TaskFlowStatus.Done ? DateTime.UtcNow : null;
    }
}
