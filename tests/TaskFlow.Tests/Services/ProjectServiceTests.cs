using Moq;
using TaskFlow.Application.Common;
using TaskFlow.Application.DTOs.Projects;
using TaskFlow.Application.Interfaces;
using TaskFlow.Application.Services;
using TaskFlow.Domain.Entities;

namespace TaskFlow.Tests.Services;

public class ProjectServiceTests
{
    private readonly Mock<IProjectRepository> _projectRepositoryMock = new();
    private readonly ProjectService _sut;

    public ProjectServiceTests()
    {
        _sut = new ProjectService(_projectRepositoryMock.Object);
    }

    [Fact]
    public async Task CreateAsync_ComDadosValidos_DeveCriarERetornarProjeto()
    {
        var userId = Guid.NewGuid();
        var request = new ProjectRequest("Projeto Teste", "Descrição");

        var result = await _sut.CreateAsync(userId, request);

        Assert.True(result.Succeeded);
        Assert.Equal("Projeto Teste", result.Value!.Name);
        _projectRepositoryMock.Verify(r => r.AddAsync(It.IsAny<Project>(), It.IsAny<CancellationToken>()), Times.Once);
        _projectRepositoryMock.Verify(r => r.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task GetByIdAsync_ComProjetoInexistente_DeveRetornarNotFound()
    {
        var userId = Guid.NewGuid();
        var projectId = Guid.NewGuid();

        _projectRepositoryMock
            .Setup(r => r.GetByIdAsync(projectId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Project?)null);

        var result = await _sut.GetByIdAsync(userId, projectId);

        Assert.False(result.Succeeded);
        Assert.Equal(ResultErrorType.NotFound, result.ErrorType);
    }

    [Fact]
    public async Task GetByIdAsync_ComProjetoDeOutroUsuario_DeveRetornarForbidden()
    {
        var donoDoProjeto = Guid.NewGuid();
        var outroUsuario = Guid.NewGuid();
        var project = new Project("Projeto de Outro Usuário", null, donoDoProjeto);

        _projectRepositoryMock
            .Setup(r => r.GetByIdAsync(project.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(project);

        var result = await _sut.GetByIdAsync(outroUsuario, project.Id);

        Assert.False(result.Succeeded);
        Assert.Equal(ResultErrorType.Forbidden, result.ErrorType);
    }

    [Fact]
    public async Task GetByIdAsync_ComProjetoDoProprioUsuario_DeveRetornarSucesso()
    {
        var userId = Guid.NewGuid();
        var project = new Project("Meu Projeto", null, userId);

        _projectRepositoryMock
            .Setup(r => r.GetByIdAsync(project.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(project);

        var result = await _sut.GetByIdAsync(userId, project.Id);

        Assert.True(result.Succeeded);
        Assert.Equal(project.Id, result.Value!.Id);
    }

    [Fact]
    public async Task DeleteAsync_ComProjetoDoProprioUsuario_DeveRemoverERetornarSucesso()
    {
        var userId = Guid.NewGuid();
        var project = new Project("Projeto a remover", null, userId);

        _projectRepositoryMock
            .Setup(r => r.GetByIdAsync(project.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(project);

        var result = await _sut.DeleteAsync(userId, project.Id);

        Assert.True(result.Succeeded);
        _projectRepositoryMock.Verify(r => r.Remove(project), Times.Once);
        _projectRepositoryMock.Verify(r => r.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }
}
