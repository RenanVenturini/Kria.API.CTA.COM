using Kria.Api.Cta.Com.LIB.Interface.BLL;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Kria.Api.Cta.Com.Controllers;

[Authorize]
[Route("[controller]")]
[ApiController]
public class ObtenerProcesoController(IObterBll consultaProcessoBll, IRetornoBll retornoBll) : Controller
{
    [HttpGet]
    [Route("ConsultaProceso")]
    public ActionResult<dynamic> ConsultaProceso(int numeroProcesso)
    {
        var resultado = consultaProcessoBll.ConsultaProceso(numeroProcesso);

        if (resultado != null)
        {
            var retorno = Ok(resultado);
            return retorno;
        }
        else
            return BadRequest(new
            {
                message = "El número de reclamo ingresado nos es válido.",
                numeroProcesso
            });
    }
}