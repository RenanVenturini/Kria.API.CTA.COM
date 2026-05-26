namespace Kria.Api.Cta.Com.LIB.Interface.DAO
{
    public interface ILogDao
    {
        public bool InserirLog(string mensagem, string status, string retorno, int codConcessionaria, int statusAlertaMsg, string userIns, int numProcesso);
    }
}
