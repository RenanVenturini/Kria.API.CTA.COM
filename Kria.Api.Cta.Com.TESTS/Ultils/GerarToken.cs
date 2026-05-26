using System.Net.Http.Json;
using Kria.Api.Cta.Com.LIB.Entidades;

namespace Kria.Api.Cta.Com.TESTS.Ultils;

public static class GerarToken
{
    private static readonly HttpClient Client = new();

    public static string Token()
    {
        var loginRequest = new TokenUsuario
        {
            IdUsuario = 1,
            Usuario = "kria",
            Senha = "m1ster",
            Role = "adm"
        };

        string url = GerarUrl.UrlAutenticacao();

        var loginResponse = Client.PostAsJsonAsync(url, loginRequest);

        var loginContent = loginResponse.Result.Content.ReadFromJsonAsync<TokenRetornoUsuario>().Result;
        string? token = loginContent?.Token ?? string.Empty;
        return token;
    }
}