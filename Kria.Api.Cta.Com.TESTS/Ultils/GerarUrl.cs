namespace Kria.Api.Cta.Com.TESTS.Ultils
{
    internal static class GerarUrl
    {
        private static readonly string Porta = "5088";
        private static readonly string Endereco = "http://localhost:";
        public static string UrlAutenticacao()
        {
            string endPoint = "/GerarToken";
            return $"{Endereco}{Porta}{endPoint}";
        }

        public static string UrlBase()
        {
            return $"{Endereco}{Porta}";
        }
    }
}
