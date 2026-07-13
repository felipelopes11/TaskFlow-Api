using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskFlow.Application.Common;
using TaskFlow.Application.DTOs.Projects;
using TaskFlow.Application.Services;

namespace TaskFlow.Api.Controllers;

[Authorize]
[Route("api/projects")]
public class ProjectsController : ApiControllerBase
{
    private readonly ProjectService _projectService;

    public ProjectsController(ProjectService projectService)
    {
        _projectService = projectService;
    }

    /// <summary>
    /// Lista os projetos do usuário autenticado, com paginação simples.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<ProjectResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResult<ProjectResponse>>> GetAll(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        CancellationToken cancellationToken = default)
    {
        var result = await _projectService.GetPagedByUserAsync(CurrentUserId, page, pageSize, cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// Obtém os detalhes de um projeto específico do usuário autenticado.
    /// </summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ProjectResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<ProjectResponse>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var result = await _projectService.GetByIdAsync(CurrentUserId, id, cancellationToken);
        return FromResult(result);
    }

    /// <summary>
    /// Cria um novo projeto para o usuário autenticado.
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(ProjectResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ProjectResponse>> Create(
        [FromBody] ProjectRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _projectService.CreateAsync(CurrentUserId, request, cancellationToken);
        if (!result.Succeeded)
            return ToErrorResult(result);

        return CreatedAtAction(nameof(GetById), new { id = result.Value!.Id }, result.Value);
    }

    /// <summary>
    /// Atualiza nome e descrição de um projeto existente.
    /// </summary>
    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(ProjectResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<ProjectResponse>> Update(
        Guid id,
        [FromBody] ProjectRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _projectService.UpdateAsync(CurrentUserId, id, request, cancellationToken);
        return FromResult(result);
    }

    /// <summary>
    /// Remove um projeto e todas as tarefas associadas a ele.
    /// </summary>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        var result = await _projectService.DeleteAsync(CurrentUserId, id, cancellationToken);
        if (!result.Succeeded)
            return ToErrorResult(result);

        return NoContent();
    }
}
