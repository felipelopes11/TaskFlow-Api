using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using TaskFlow.Infrastructure.Persistence;

namespace TaskFlow.Tests.Integration;

/// <summary>
/// Sobe a aplicação inteira (pipeline HTTP real, autenticação JWT, etc.) em
/// memória para testes de integração, trocando o SQLite por um banco
/// InMemory isolado por instância de fábrica.
/// </summary>
public class TaskFlowWebApplicationFactory : WebApplicationFactory<Program>
{
    private readonly string _databaseName = Guid.NewGuid().ToString();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureServices(services =>
        {
            // Remove o registro do DbContext (SQLite) feito por AddInfrastructure,
            // incluindo os serviços internos do provider EF Core (que não ficam
            // amarrados apenas ao DbContextOptions<TaskFlowDbContext> e, se
            // deixados, fazem o EF enxergar dois providers registrados ao mesmo
            // tempo — SQLite e InMemory — e lançar uma exceção).
            var descriptorsToRemove = services
                .Where(d =>
                    d.ServiceType == typeof(DbContextOptions<TaskFlowDbContext>) ||
                    d.ServiceType == typeof(TaskFlowDbContext) ||
                    (d.ServiceType.Namespace is not null &&
                     d.ServiceType.Namespace.StartsWith("Microsoft.EntityFrameworkCore", StringComparison.Ordinal)))
                .ToList();

            foreach (var descriptor in descriptorsToRemove)
                services.Remove(descriptor);

            services.AddDbContext<TaskFlowDbContext>(options =>
                options.UseInMemoryDatabase(_databaseName));
        });
    }
}
