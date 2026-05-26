using Kria.Api.FaleConosco.Entidades;
using Kria.Lib.BancoDeDados.Interfaces;
using Microsoft.AspNetCore.Routing;

namespace Kria.Api.Cta.Com.LIB.DAO
{

    public class UsuarioTokenDAO
    {

        private IBancoDeDados _bancoDeDados;

        public UsuarioTokenDAO()
        {
            _bancoDeDados = new DbContext().ObterConexaoBd();
        }

        public UsuarioToken ObterUsuario(string usuario, string senha)
        {
            var lg = new List<UsuarioToken>();

            lg.Add(new UsuarioToken { IdUsuario = 1, Usuario = "kria", Senha = "m1ster", Role = "adm" });
            lg.Add(new UsuarioToken { IdUsuario = 2, Usuario = "renovias", Senha = "R3n0v1a5", Role = "adm" });
            lg.Add(new UsuarioToken { IdUsuario = 3, Usuario = "le", Senha = "le@2025!@#", Role = "adm" });

            var retorno = lg.Where(x => x.Usuario.ToLower() == usuario.ToLower() && x.Senha == senha.ToLower()).FirstOrDefault();

            if (retorno != null)
                return retorno;
            else
                return new UsuarioToken();
        }
    }
}
