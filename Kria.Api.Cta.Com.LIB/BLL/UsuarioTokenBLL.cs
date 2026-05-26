using Kria.Api.Cta.Com.LIB.DAO;
using Kria.Api.FaleConosco.Entidades;

namespace Kria.Api.Cta.Com.LIB.BLL
{
    public class UsuarioTokenBLL
    {
       
        private DAO.UsuarioTokenDAO objUsuarioToken;


        public UsuarioTokenBLL()
        {
           
            objUsuarioToken = new UsuarioTokenDAO();
        }

        public UsuarioToken ObterUsuario(string usuario, string senha)
        {
            if (string.IsNullOrEmpty(usuario) || string.IsNullOrEmpty(senha)) return new UsuarioToken();
            return objUsuarioToken.ObterUsuario(usuario, senha);
        }
    }
}
