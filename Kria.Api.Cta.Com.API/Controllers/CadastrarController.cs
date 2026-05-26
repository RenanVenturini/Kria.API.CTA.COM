using Kria.Api.Cta.Com.LIB.BLL;
using Kria.Api.Cta.Com.LIB.Entidades;
using Kria.Api.Cta.Com.LIB.Entidades.Dto;
using Kria.Api.Cta.Com.LIB.Interface.BLL;
using Kria.Api.Cta.Com.LIB.Interface.DAO;
using Kria.Api.Cta.Com.LIB.Ultils.Log;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace Kria.Api.Cta.Com.Controllers;

[Authorize]
[Route("[controller]")]
[ApiController]
public class CadastrarController(
    ICadastrarProcessoBll cadastrarProcessoBll,
    ILogDisc logDisc,
    IRetornoBll retornoBll)
    : Controller
{

    [HttpPost]
    [Route("Solicitacao")]
    public ActionResult<dynamic> Solicitacao([FromBody] Solicitacao solicitacao)
    {
        HttpContext.Items["RequestBody"] = solicitacao;
        logDisc.Logar(JsonSerializer.Serialize(solicitacao), "1_Cadastrar_Solicitacao_Obj_solicitacao");
        TabProcessosAb processo = cadastrarProcessoBll.Inserir(solicitacao);
        ObjectResult retorno = retornoBll.RetornoPadrao<Solicitacao, TabProcessosAb>(solicitacao, processo,$"Solicitacao::Inserir:", processo.UserIns);
        return retorno;
    }
   
}