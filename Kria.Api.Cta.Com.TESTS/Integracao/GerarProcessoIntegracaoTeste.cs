using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using Kria.Api.Cta.Com.LIB.Entidades;
using Kria.Api.Cta.Com.TESTS.Ultils;

namespace Kria.Api.Cta.Com.TESTS.Integracao;

public class GerarProcessoIntegracaoTeste
{
    private readonly HttpClient _client = new();
    private readonly string? _token;

    public GerarProcessoIntegracaoTeste()
    {
        _client.BaseAddress = new System.Uri(GerarUrl.UrlBase());
        _token = GerarToken.Token();
    }

    [Fact]
    public async Task InserirSolicitudRegistro_DeveRetornarOkQuandoDadosValidos()
    {
        // Arrange
        var jsonPayload = @"
                            {
                              ""tipoAtencion"": ""RECLAMO"",
                              ""nombre"": ""Javier Santiago"",
                              ""tipoDocumento"": ""DNI"",
                              ""numeroDocumento"": ""123456789"",
                              ""telefono"": ""51 1 234 5678"",
                              ""correo"": ""JavierSantiago@teste.com.pe"",
                              ""produtoRelacionado"": ""104"",
                              ""temaRelacionado"": ""1041"",
                              ""mensaje"": ""Teste de dados no banco""
                            }
                            ";

        var requestContent = new StringContent(jsonPayload, Encoding.UTF8, "application/json");

        // Act
        var request = new HttpRequestMessage(HttpMethod.Post, $"/SolicitudRegistro");
        request.Content = requestContent;
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _token);
        var response = await _client.SendAsync(request);

        // Assert
        response.EnsureSuccessStatusCode();
        var returnResponse = await response.Content.ReadFromJsonAsync<APIResposta<Solicitud>>();

        Assert.NotNull(returnResponse);
        Assert.True(returnResponse?.Data.NumProcesso > 0);
        Assert.Equal("Dados inseridos", returnResponse?.Message);
    }
    
     [Fact]
    public async Task InserirSolicitudRegistro_DeveRetornarOKQuandoDadosInvalidos()
    {
        var jsonPayload = @"
                            {
                              ""tipoAtencion"": """",
                              ""nombre"": ""Javier "",
                              ""tipoDocumento"": ""DNI"",
                              ""numeroDocumento"": """",
                              ""telefono"": """",
                              ""correo"": ""@teste.com.pe"",
                              ""produtoRelacionado"": """",
                              ""temaRelacionado"": """",
                              ""mensaje"": """"
                            }
                            ";

        var requestContent = new StringContent(jsonPayload, Encoding.UTF8, "application/json");
        var request = new HttpRequestMessage(HttpMethod.Post, "/SolicitudRegistro");
        request.Content = requestContent;
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _token);
        var response = await _client.SendAsync(request);

        Assert.Equal(System.Net.HttpStatusCode.OK, response.StatusCode);
    }
}