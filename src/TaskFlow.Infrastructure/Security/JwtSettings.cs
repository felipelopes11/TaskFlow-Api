namespace TaskFlow.Infrastructure.Security;

/// <summary>
/// Configurações necessárias para emissão e validação de tokens JWT,
/// carregadas da seção "Jwt" do appsettings.json.
/// </summary>
public class JwtSettings
{
    public const string SectionName = "Jwt";

    public string Secret { get; set; } = string.Empty;
    public string Issuer { get; set; } = string.Empty;
    public string Audience { get; set; } = string.Empty;
    public int ExpirationMinutes { get; set; } = 60;
}
