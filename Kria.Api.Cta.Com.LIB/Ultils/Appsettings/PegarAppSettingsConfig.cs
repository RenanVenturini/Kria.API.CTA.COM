
using Microsoft.Extensions.Configuration;

namespace Kria.Api.Cta.Com.LIB.Ultils.Appsettings;

public static class PegarAppSettingsConfig
{
    private static readonly IConfiguration Configuration = Settings.ObterAppSettings();
    public static string Obter(string cabecalho, string chave) => Configuration?.GetSection(cabecalho).GetSection(chave).Value ?? string.Empty;
    
    public static string Obter(string chave) => Configuration?.GetSection(chave).Value ?? string.Empty;
}