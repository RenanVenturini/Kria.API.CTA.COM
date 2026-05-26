using Kria.Api.Cta.Com.LIB.BLL;
using Kria.Api.FaleConosco.Entidades;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Kria.Api.Cta.Com.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class AutenticacaoController : ControllerBase
    {
        private UsuarioTokenBLL _objUsuarioToken;

        public AutenticacaoController()
        {
            _objUsuarioToken = new UsuarioTokenBLL() ;
        }

        [HttpPost]
        [Route("GerarToken")]
        [AllowAnonymous]
        public ActionResult<dynamic> GerarToken([FromBody] UsuarioToken usuario)
        {
            var user = _objUsuarioToken.ObterUsuario(usuario.Usuario, usuario.Senha);

            if (user == null! || user.IdUsuario == 0)
                return NotFound(new { message = "Usuário ou senha inválidos" });

            var token = TokenBLL.GerarToken(user);
            user.Senha = "";
            return new
            {
                user = user,
                token = token
            };
        }


        [HttpGet]
        [Route("ValidarToken")]
        [Authorize]
        public ActionResult<dynamic> ValidarToken() => Ok();


    }
}
