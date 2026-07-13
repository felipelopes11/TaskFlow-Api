using TaskFlow.Domain.Entities;
using TaskFlow.Domain.Exceptions;

namespace TaskFlow.Tests.Domain;

public class ProjectTests
{
    [Fact]
    public void Constructor_ComDadosValidos_DeveCriarProjeto()
    {
        var userId = Guid.NewGuid();

        var project = new Project("Meu Projeto", "Descrição", userId);

        Assert.Equal("Meu Projeto", project.Name);
        Assert.Equal("Descrição", project.Description);
        Assert.Equal(userId, project.UserId);
        Assert.NotEqual(Guid.Empty, project.Id);
    }

    [Fact]
    public void Constructor_ComNomeVazio_DeveLancarDomainException()
    {
        Assert.Throws<DomainException>(() => new Project(string.Empty, null, Guid.NewGuid()));
    }

    [Fact]
    public void Constructor_ComUserIdVazio_DeveLancarDomainException()
    {
        Assert.Throws<DomainException>(() => new Project("Projeto", null, Guid.Empty));
    }

    [Fact]
    public void Constructor_ComNomeMuitoLongo_DeveLancarDomainException()
    {
        var nomeLongo = new string('a', 151);

        Assert.Throws<DomainException>(() => new Project(nomeLongo, null, Guid.NewGuid()));
    }

    [Fact]
    public void Update_ComDadosValidos_DeveAtualizarNomeEDescricao()
    {
        var project = new Project("Nome Original", "Descrição Original", Guid.NewGuid());

        project.Update("Novo Nome", "Nova Descrição");

        Assert.Equal("Novo Nome", project.Name);
        Assert.Equal("Nova Descrição", project.Description);
    }
}
