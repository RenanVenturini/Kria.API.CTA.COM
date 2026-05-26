namespace Kria.Api.Cta.Com.LIB.Entidades;

public class TabProcessosComLog
{
    public int IdLog { get; set; }
    public string ConteudoLog { get; set; }
    public DateTime DataLog { get; set; }
    public string Status { get; set; }
    public string Retorno { get; set; }
    public int CodConcessionaria { get; set; }
    public int StatusAlertaMsg { get; set; }
    public string UserIns { get; set; }
    public DateTime DataIns { get; set; }
    public int NumProcesso { get; set; }
    public string DataMod { get; set; }
    public string UserMod { get; set; }




    public TabProcessosComLog(int codConcessionaria, int statusAlertaMsg, string userIns, int numProcesso, string status, string retorno)
    {
        CodConcessionaria = codConcessionaria;
        StatusAlertaMsg = statusAlertaMsg;
        UserIns = userIns;
        DataIns = DateTime.Now;
        NumProcesso = numProcesso;
        Status = status;
        Retorno = retorno;
    }
}
