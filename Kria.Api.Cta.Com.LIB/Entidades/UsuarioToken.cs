namespace Kria.Api.FaleConosco.Entidades
{
    public  class UsuarioToken
    {
        public int IdUsuario { get; set; }
        public string Usuario { get; set; } = String.Empty;
        public string Senha { get; set; } = String.Empty;
        public string Role { get; set; } = String.Empty;
    }
}
