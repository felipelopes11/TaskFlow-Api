using TaskFlow.Application.Common;
using TaskFlow.Application.DTOs.Projects;
using TaskFlow.Application.Interfaces;
using TaskFlow.Domain.Entities;
using TaskFlow.Domain.Exceptions;

namespace TaskFlow.Application.Services;

public class ProjectService
{
    private readonly IProjectRepository _projectRepository;

    public ProjectService(IProjectRepository projectRepository)
    {
        _projectRepository = projectRepository;
    }

    public async Task<Result<ProjectResponse>> CreateAsync(
        Guid userId,
        ProjectRequest request,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var project = new Project(request.Name, request.Description, userId);
            await _projectRepository.AddAsync(project, cancellationToken);
            await _projectRepository.SaveChangesAsync(cancellationToken);

            return Result<ProjectResponse>.Success(ToResponse(project));
        }
        catch (DomainException ex)
        {
            return Result<ProjectResponse>.Failure(ex.Message);
        }
    }

    public async Task<PagedResult<ProjectResponse>> GetPagedByUserAsync(
        Guid userId,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        page = page < 1 ? 1 : page;
        pageSize = pageSize is < 1 or > 100 ? 10 : pageSize;

        var (items, totalCount) = await _projectRepository.GetPagedByUserAsync(userId, page, pageSize, cancellationToken);

        return new PagedResult<ProjectResponse>
        {
            Items = items.Select(ToResponse).ToList(),
            Page = page,
            PageSize = pageSize,
            TotalCount = totalCount
        };
    }

    public async Task<Result<ProjectResponse>> GetByIdAsync(
        Guid userId,
        Guid projectId,
        CancellationToken cancellationToken = default)
    {
        var project = await _projectRepository.GetByIdAsync(projectId, cancellationToken);
        if (project is null)
            return Result<ProjectResponse>.Failure("Projeto não encontrado.", ResultErrorType.NotFound);

        if (project.UserId != userId)
            return Result<ProjectResponse>.Failure("Você não tem acesso a este projeto.", ResultErrorType.Forbidden);

        return Result<ProjectResponse>.Success(ToResponse(project));
    }

    public async Task<Result<ProjectResponse>> UpdateAsync(
        Guid userId,
        Guid projectId,
        ProjectRequest request,
        CancellationToken cancellationToken = default)
    {
        var project = await _projectRepository.GetByIdAsync(projectId, cancellationToken);
        if (project is null)
            return Result<ProjectResponse>.Failure("Projeto não encontrado.", ResultErrorType.NotFound);

        if (project.UserId != userId)
            return Result<ProjectResponse>.Failure("Você não tem acesso a este projeto.", ResultErrorType.Forbidden);

        try
        {
            project.Update(request.Name, request.Description);
            _projectRepository.Update(project);
            await _projectRepository.SaveChangesAsync(cancellationToken);

            return Result<ProjectResponse>.Success(ToResponse(project));
        }
        catch (DomainException ex)
        {
            return Result<ProjectResponse>.Failure(ex.Message);
        }
    }

    public async Task<Result<bool>> DeleteAsync(
        Guid userId,
        Guid projectId,
        CancellationToken cancellationToken = default)
    {
        var project = await _projectRepository.GetByIdAsync(projectId, cancellationToken);
        if (project is null)
            return Result<bool>.Failure("Projeto não encontrado.", ResultErrorType.NotFound);

        if (project.UserId != userId)
            return Result<bool>.Failure("Você não tem acesso a este projeto.", ResultErrorType.Forbidden);

        _projectRepository.Remove(project);
        await _projectRepository.SaveChangesAsync(cancellationToken);

        return Result<bool>.Success(true);
    }

    private static ProjectResponse ToResponse(Project project) => new(
        project.Id,
        project.Name,
        project.Description,
        project.CreatedAt,
        project.Tasks.Count);
}
