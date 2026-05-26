using System.Net.Http.Json;
using System.Text.Json;
using Kria.Api.Cta.Com.LIB.Entidades;
using Kria.Api.Cta.Com.TESTS.Ultils;

namespace Kria.Api.Cta.Com.TESTS.Integracao
{
    public class AutenticacaoTeste
    {
        private readonly HttpClient _client = new();
        [Fact]
        public async Task PostAutenticacaoRetornarTokenValido()
        {
            // Arrange
            var loginRequest = new TokenUsuario
            {
                IdUsuario = 1,
                Usuario = "kria",
                Senha = "m1ster",
                Role = "adm"
            };
            string url = GerarUrl.UrlAutenticacao();
            var loginResponse = await _client.PostAsJsonAsync(url, loginRequest);
            
            // Act:
            loginResponse.EnsureSuccessStatusCode();
            var responseContent = await loginResponse.Content.ReadAsStringAsync();

            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            var loginContent = JsonSerializer.Deserialize<TokenRetornoUsuario>(responseContent, options);
            
            // Assert:
            Assert.NotNull(loginContent?.Token);
        }
    }
}
