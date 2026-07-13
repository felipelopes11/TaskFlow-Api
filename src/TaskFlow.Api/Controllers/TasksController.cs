using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskFlow.Application.Common;
using TaskFlow.Application.DTOs.Tasks;
using TaskFlow.Application.Services;
using TaskFlow.Domain.Enums;

namespace TaskFlow.Api.Controllers;

[Authorize]
[Route("api")]
public class TasksController : ApiControllerBase
{
    private readonly TaskItemService _taskItemService;

    public TasksController(TaskItemService taskItemService)
    {
        _taskItemService = taskItemService;
    }

    /// <summary>
    /// Lista as tarefas de um projeto, com filtro opcional por status/prioridade e paginação.
    /// </summary>
    [HttpGet("projects/{projectId:guid}/tasks")]
    [ProducesResponseType(typeof(PagedResult<TaskItemResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<PagedResult<TaskItemResponse>>> GetAllByProject(
        Guid projectId,
        [FromQuery] TaskFlowStatus? status,
        [FromQuery] TaskPriority? priority,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        CancellationToken cancellationToken = default)
    {
        var result = await _taskItemService.GetPagedByProjectAsync(
            CurrentUserId, projectId, status, priority, page, pageSize, cancellationToken);

        return FromResult(result);
    }

    /// <summary>
    /// Obtém os detalhes de uma tarefa específica.
    /// </summary>
    [HttpGet("tasks/{id:guid}")]
    [ProducesResponseType(typeof(TaskItemResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<TaskItemResponse>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var result = await _taskItemService.GetByIdAsync(CurrentUserId, id, cancellationToken);
        return FromResult(result);
    }

    /// <summary>
    /// Cria uma nova tarefa dentro de um projeto.
    /// </summary>
    [HttpPost("projects/{projectId:guid}/tasks")]
    [ProducesResponseType(typeof(TaskItemResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<TaskItemResponse>> Create(
        Guid projectId,
        [FromBody] TaskItemRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _taskItemService.CreateAsync(CurrentUserId, projectId, request, cancellationToken);
        if (!result.Succeeded)
            return ToErrorResult(result);

        return CreatedAtAction(nameof(GetById), new { id = result.Value!.Id }, result.Value);
    }

    /// <summary>
    /// Atualiza os dados (título, descrição, prioridade, prazo) de uma tarefa.
    /// </summary>
    [HttpPut("tasks/{id:guid}")]
    [ProducesResponseType(typeof(TaskItemResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<TaskItemResponse>> Update(
        Guid id,
        [FromBody] TaskItemRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _taskItemService.UpdateAsync(CurrentUserId, id, request, cancellationToken);
        return FromResult(result);
    }

    /// <summary>
    /// Altera o status de uma tarefa (Todo, InProgress, Done), respeitando as
    /// regras de transição do domínio.
    /// </summary>
    [HttpPatch("tasks/{id:guid}/status")]
    [ProducesResponseType(typeof(TaskItemResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<TaskItemResponse>> ChangeStatus(
        Guid id,
        [FromBody] ChangeTaskStatusRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _taskItemService.ChangeStatusAsync(CurrentUserId, id, request.Status, cancellationToken);
        return FromResult(result);
    }

    /// <summary>
    /// Remove uma tarefa.
    /// </summary>
    [HttpDelete("tasks/{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        var result = await _taskItemService.DeleteAsync(CurrentUserId, id, cancellationToken);
        if (!result.Succeeded)
            return ToErrorResult(result);

        return NoContent();
    }
}
