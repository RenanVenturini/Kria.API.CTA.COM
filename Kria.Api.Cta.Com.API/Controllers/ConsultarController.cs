using Kria.Api.Cta.Com.LIB.Entidades.Dto;
using Kria.Api.Cta.Com.LIB.Interface.BLL;
using Kria.Api.Cta.Com.LIB.Interface.DAO;
using Kria.Api.Cta.Com.LIB.Ultils;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Oracle.ManagedDataAccess.Client;

namespace Kria.Api.Cta.Com.Controllers;

[Authorize]
[Route("[controller]")]
[ApiController]
public class ConsultarController(IConsultaBll consultaProcessoBll, IRetornoBll retornoBll, IConvertString convertString) : Controller
{
    [HttpGet]
    [Route("Solicitacao")]
    public ActionResult<dynamic> ConsultarSolicitacao(int numeroProcesso)
    {
        return consultaProcessoBll.ConsultarSolicitacao(numeroProcesso);
    }
    
    [HttpGet]
    [Route("ObterConcessionaria")]
    public ActionResult<dynamic> ObterConcessionaria(string latitude, string longitude)
    {
        HttpContext.Items["RequestBody"] = $"latitude: {latitude} longitude: {longitude}";

        var _ = convertString.TryParseLatLon(latitude, longitude, out var lat, out var lon, out var err);
        Posicao possicao = new() { Latitude = lat, Longitude = lon };

        InformacoesLocalizacaoDto obterConcessionaria = consultaProcessoBll.ObterConcessionaria(possicao.Latitude, possicao.Longitude);

        ObjectResult retorno = retornoBll.RetornoPadrao(obterConcessionaria, "Dados encontrado", "ConsultarConcessionaria::Mapeamento", "");
        return retorno;
    }

}