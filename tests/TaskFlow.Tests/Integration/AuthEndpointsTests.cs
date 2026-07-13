using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using TaskFlow.Application.DTOs.Auth;
using TaskFlow.Application.DTOs.Projects;

namespace TaskFlow.Tests.Integration;

public class AuthEndpointsTests : IClassFixture<TaskFlowWebApplicationFactory>
{
    private readonly HttpClient _client;

    public AuthEndpointsTests(TaskFlowWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Register_ComDadosValidos_DeveRetornar200ETokenValido()
    {
        var request = new RegisterRequest("Felipe Lopes", $"felipe.{Guid.NewGuid()}@example.com", "senha123");

        var response = await _client.PostAsJsonAsync("/api/auth/register", request);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<AuthResponse>();
        Assert.NotNull(body);
        Assert.False(string.IsNullOrWhiteSpace(body!.Token));
        Assert.Equal(request.Email, body.Email);
    }

    [Fact]
    public async Task Register_ComEmailDuplicado_DeveRetornar409()
    {
        var email = $"duplicado.{Guid.NewGuid()}@example.com";
        var request = new RegisterRequest("Felipe Lopes", email, "senha123");

        await _client.PostAsJsonAsync("/api/auth/register", request);
        var response = await _client.PostAsJsonAsync("/api/auth/register", request);

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task Register_ComEmailInvalido_DeveRetornar400()
    {
        var request = new RegisterRequest("Felipe Lopes", "email-invalido", "senha123");

        var response = await _client.PostAsJsonAsync("/api/auth/register", request);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Login_ComCredenciaisInvalidas_DeveRetornar401()
    {
        var request = new LoginRequest("naoexiste@example.com", "senhaqualquer");

        var response = await _client.PostAsJsonAsync("/api/auth/login", request);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task GetProjects_SemToken_DeveRetornar401()
    {
        var response = await _client.GetAsync("/api/projects");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task FluxoCompleto_RegistrarELoginECriarProjeto_DeveFuncionar()
    {
        var registerRequest = new RegisterRequest("Felipe Lopes", $"fluxo.{Guid.NewGuid()}@example.com", "senha123");
        var registerResponse = await _client.PostAsJsonAsync("/api/auth/register", registerRequest);
        var auth = await registerResponse.Content.ReadFromJsonAsync<AuthResponse>();

        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", auth!.Token);

        var projectRequest = new ProjectRequest("Projeto de Integração", "Criado via teste de integração");
        var createResponse = await _client.PostAsJsonAsync("/api/projects", projectRequest);

        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);
        var project = await createResponse.Content.ReadFromJsonAsync<ProjectResponse>();
        Assert.NotNull(project);
        Assert.Equal("Projeto de Integração", project!.Name);

        var listResponse = await _client.GetAsync("/api/projects");
        Assert.Equal(HttpStatusCode.OK, listResponse.StatusCode);
    }
}
