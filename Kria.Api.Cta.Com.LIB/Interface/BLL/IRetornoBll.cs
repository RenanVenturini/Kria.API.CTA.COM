using Kria.Api.Cta.Com.LIB.Entidades;
using Microsoft.AspNetCore.Mvc;

namespace Kria.Api.Cta.Com.LIB.Interface.BLL;

public interface IRetornoBll
{
    public ObjectResult RetornoPadrao<TSolicitacao, TAb>(TSolicitacao solicitacao, TAb processo, string mensagemLog = "", string userIns = "");
    public ObjectResult RetornoPadrao<T>(T objeto, string mensagem, string mensagemLog = "", int codConcessionaria = 0, string userIns = "", int numProcesso = 0);
}
