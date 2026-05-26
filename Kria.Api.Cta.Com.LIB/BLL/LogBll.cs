using Kria.Api.Cta.Com.LIB.Interface.BLL;
using Kria.Api.Cta.Com.LIB.Interface.DAO;
using Newtonsoft.Json;

namespace Kria.Api.Cta.Com.LIB.BLL;

public class LogBll(ILogDao logDao) : ILogBll
{
    public bool InserirLog(object mensagem, string status, string retorno, int codConcessionaria, int statusAlertaMsg, string userIns, int numProcesso) => logDao.InserirLog(JsonEmString(mensagem), status, retorno, codConcessionaria, statusAlertaMsg, userIns, numProcesso);

    private string JsonEmString(object mensagem)
    {
        var jsonEmString = JsonConvert.SerializeObject(mensagem);
        return jsonEmString;
    }
}