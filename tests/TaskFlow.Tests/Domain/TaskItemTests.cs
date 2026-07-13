using TaskFlow.Domain.Entities;
using TaskFlow.Domain.Enums;
using TaskFlow.Domain.Exceptions;

namespace TaskFlow.Tests.Domain;

public class TaskItemTests
{
    private static TaskItem CreateTask(TaskPriority priority = TaskPriority.Medium) =>
        new("Título de teste", "Descrição de teste", priority, null, Guid.NewGuid());

    [Fact]
    public void Constructor_DeveIniciarComStatusTodo()
    {
        var task = CreateTask();

        Assert.Equal(TaskFlowStatus.Todo, task.Status);
        Assert.Null(task.CompletedAt);
    }

    [Fact]
    public void Constructor_ComTituloVazio_DeveLancarDomainException()
    {
        Assert.Throws<DomainException>(() =>
            new TaskItem(string.Empty, null, TaskPriority.Low, null, Guid.NewGuid()));
    }

    [Fact]
    public void Constructor_ComProjectIdVazio_DeveLancarDomainException()
    {
        Assert.Throws<DomainException>(() =>
            new TaskItem("Título válido", null, TaskPriority.Low, null, Guid.Empty));
    }

    [Fact]
    public void ChangeStatus_DeTodoParaInProgress_DevePermitir()
    {
        var task = CreateTask();

        task.ChangeStatus(TaskFlowStatus.InProgress);

        Assert.Equal(TaskFlowStatus.InProgress, task.Status);
        Assert.Null(task.CompletedAt);
    }

    [Fact]
    public void ChangeStatus_DeInProgressParaDone_DevePermitirEDefinirCompletedAt()
    {
        var task = CreateTask();
        task.ChangeStatus(TaskFlowStatus.InProgress);

        task.ChangeStatus(TaskFlowStatus.Done);

        Assert.Equal(TaskFlowStatus.Done, task.Status);
        Assert.NotNull(task.CompletedAt);
    }

    [Fact]
    public void ChangeStatus_DeTodoDiretoParaDone_DeveLancarDomainException()
    {
        var task = CreateTask();

        var exception = Assert.Throws<DomainException>(() => task.ChangeStatus(TaskFlowStatus.Done));

        Assert.Contains("InProgress", exception.Message);
    }

    [Fact]
    public void ChangeStatus_DeDoneParaInProgress_DevePermitirRegressaoELimparCompletedAt()
    {
        var task = CreateTask();
        task.ChangeStatus(TaskFlowStatus.InProgress);
        task.ChangeStatus(TaskFlowStatus.Done);

        task.ChangeStatus(TaskFlowStatus.InProgress);

        Assert.Equal(TaskFlowStatus.InProgress, task.Status);
        Assert.Null(task.CompletedAt);
    }

    [Fact]
    public void ChangeStatus_ParaOMesmoStatus_NaoDeveAlterarNada()
    {
        var task = CreateTask();
        task.ChangeStatus(TaskFlowStatus.InProgress);

        task.ChangeStatus(TaskFlowStatus.InProgress);

        Assert.Equal(TaskFlowStatus.InProgress, task.Status);
    }

    [Fact]
    public void SetDueDate_ComDataNoPassadoETarefaNaoConcluida_DeveLancarDomainException()
    {
        var task = CreateTask();

        Assert.Throws<DomainException>(() => task.SetDueDate(DateTime.UtcNow.AddDays(-1)));
    }

    [Fact]
    public void UpdateDetails_ComDadosValidos_DeveAtualizarCampos()
    {
        var task = CreateTask();
        var novoPrazo = DateTime.UtcNow.AddDays(5);

        task.UpdateDetails("Novo título", "Nova descrição", TaskPriority.High, novoPrazo);

        Assert.Equal("Novo título", task.Title);
        Assert.Equal("Nova descrição", task.Description);
        Assert.Equal(TaskPriority.High, task.Priority);
        Assert.Equal(novoPrazo, task.DueDate);
    }
}
