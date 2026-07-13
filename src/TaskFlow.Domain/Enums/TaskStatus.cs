namespace TaskFlow.Domain.Enums;

/// <summary>
/// Representa o estágio de execução de uma tarefa dentro de um projeto.
/// </summary>
public enum TaskFlowStatus
{
    Todo = 0,
    InProgress = 1,
    Done = 2
}
