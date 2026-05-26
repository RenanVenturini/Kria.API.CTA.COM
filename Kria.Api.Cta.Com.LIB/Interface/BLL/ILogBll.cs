namespace Kria.Api.Cta.Com.LIB.Interface.BLL
{
    public interface ILogBll
    {
        public bool InserirLog(object json, string status, string retorno, int codConcessionaria, int statusAlertaMsg, string userIns, int numProcesso);
    }
}
