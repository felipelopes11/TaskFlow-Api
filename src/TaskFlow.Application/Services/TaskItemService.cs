using TaskFlow.Application.Common;
using TaskFlow.Application.DTOs.Tasks;
using TaskFlow.Application.Interfaces;
using TaskFlow.Domain.Entities;
using TaskFlow.Domain.Enums;
using TaskFlow.Domain.Exceptions;

namespace TaskFlow.Application.Services;

public class TaskItemService
{
    private readonly ITaskItemRepository _taskItemRepository;
    private readonly IProjectRepository _projectRepository;

    public TaskItemService(ITaskItemRepository taskItemRepository, IProjectRepository projectRepository)
    {
        _taskItemRepository = taskItemRepository;
        _projectRepository = projectRepository;
    }

    public async Task<Result<TaskItemResponse>> CreateAsync(
        Guid userId,
        Guid projectId,
        TaskItemRequest request,
        CancellationToken cancellationToken = default)
    {
        var project = await _projectRepository.GetByIdAsync(projectId, cancellationToken);
        if (project is null)
            return Result<TaskItemResponse>.Failure("Projeto não encontrado.", ResultErrorType.NotFound);

        if (project.UserId != userId)
            return Result<TaskItemResponse>.Failure("Você não tem acesso a este projeto.", ResultErrorType.Forbidden);

        try
        {
            var task = new TaskItem(request.Title, request.Description, request.Priority, request.DueDate, projectId);
            await _taskItemRepository.AddAsync(task, cancellationToken);
            await _taskItemRepository.SaveChangesAsync(cancellationToken);

            return Result<TaskItemResponse>.Success(ToResponse(task));
        }
        catch (DomainException ex)
        {
            return Result<TaskItemResponse>.Failure(ex.Message);
        }
    }

    public async Task<Result<PagedResult<TaskItemResponse>>> GetPagedByProjectAsync(
        Guid userId,
        Guid projectId,
        TaskFlowStatus? status,
        TaskPriority? priority,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        var project = await _projectRepository.GetByIdAsync(projectId, cancellationToken);
        if (project is null)
            return Result<PagedResult<TaskItemResponse>>.Failure("Projeto não encontrado.", ResultErrorType.NotFound);

        if (project.UserId != userId)
            return Result<PagedResult<TaskItemResponse>>.Failure("Você não tem acesso a este projeto.", ResultErrorType.Forbidden);

        page = page < 1 ? 1 : page;
        pageSize = pageSize is < 1 or > 100 ? 10 : pageSize;

        var (items, totalCount) = await _taskItemRepository.GetPagedByProjectAsync(
            projectId, status, priority, page, pageSize, cancellationToken);

        var result = new PagedResult<TaskItemResponse>
        {
            Items = items.Select(ToResponse).ToList(),
            Page = page,
            PageSize = pageSize,
            TotalCount = totalCount
        };

        return Result<PagedResult<TaskItemResponse>>.Success(result);
    }

    public async Task<Result<TaskItemResponse>> GetByIdAsync(
        Guid userId,
        Guid taskId,
        CancellationToken cancellationToken = default)
    {
        var task = await _taskItemRepository.GetByIdAsync(taskId, cancellationToken);
        if (task is null || task.Project is null)
            return Result<TaskItemResponse>.Failure("Tarefa não encontrada.", ResultErrorType.NotFound);

        if (task.Project.UserId != userId)
            return Result<TaskItemResponse>.Failure("Você não tem acesso a esta tarefa.", ResultErrorType.Forbidden);

        return Result<TaskItemResponse>.Success(ToResponse(task));
    }

    public async Task<Result<TaskItemResponse>> UpdateAsync(
        Guid userId,
        Guid taskId,
        TaskItemRequest request,
        CancellationToken cancellationToken = default)
    {
        var task = await _taskItemRepository.GetByIdAsync(taskId, cancellationToken);
        if (task is null || task.Project is null)
            return Result<TaskItemResponse>.Failure("Tarefa não encontrada.", ResultErrorType.NotFound);

        if (task.Project.UserId != userId)
            return Result<TaskItemResponse>.Failure("Você não tem acesso a esta tarefa.", ResultErrorType.Forbidden);

        try
        {
            task.UpdateDetails(request.Title, request.Description, request.Priority, request.DueDate);
            _taskItemRepository.Update(task);
            await _taskItemRepository.SaveChangesAsync(cancellationToken);

            return Result<TaskItemResponse>.Success(ToResponse(task));
        }
        catch (DomainException ex)
        {
            return Result<TaskItemResponse>.Failure(ex.Message);
        }
    }

    public async Task<Result<TaskItemResponse>> ChangeStatusAsync(
        Guid userId,
        Guid taskId,
        TaskFlowStatus newStatus,
        CancellationToken cancellationToken = default)
    {
        var task = await _taskItemRepository.GetByIdAsync(taskId, cancellationToken);
        if (task is null || task.Project is null)
            return Result<TaskItemResponse>.Failure("Tarefa não encontrada.", ResultErrorType.NotFound);

        if (task.Project.UserId != userId)
            return Result<TaskItemResponse>.Failure("Você não tem acesso a esta tarefa.", ResultErrorType.Forbidden);

        try
        {
            task.ChangeStatus(newStatus);
            _taskItemRepository.Update(task);
            await _taskItemRepository.SaveChangesAsync(cancellationToken);

            return Result<TaskItemResponse>.Success(ToResponse(task));
        }
        catch (DomainException ex)
        {
            return Result<TaskItemResponse>.Failure(ex.Message);
        }
    }

    public async Task<Result<bool>> DeleteAsync(
        Guid userId,
        Guid taskId,
        CancellationToken cancellationToken = default)
    {
        var task = await _taskItemRepository.GetByIdAsync(taskId, cancellationToken);
        if (task is null || task.Project is null)
            return Result<bool>.Failure("Tarefa não encontrada.", ResultErrorType.NotFound);

        if (task.Project.UserId != userId)
            return Result<bool>.Failure("Você não tem acesso a esta tarefa.", ResultErrorType.Forbidden);

        _taskItemRepository.Remove(task);
        await _taskItemRepository.SaveChangesAsync(cancellationToken);

        return Result<bool>.Success(true);
    }

    private static TaskItemResponse ToResponse(TaskItem task) => new(
        task.Id,
        task.Title,
        task.Description,
        task.Status,
        task.Priority,
        task.DueDate,
        task.CreatedAt,
        task.CompletedAt,
        task.ProjectId);
}
