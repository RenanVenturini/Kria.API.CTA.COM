namespace Kria.Api.Cta.Com.LIB.Entidades;

public class TabProcessosCom
{
    private string mensagem;

    public string ConteudoLog { get; private set; }
    public DateTime DataLog { get; private set; }
    public string Status { get; private set; }
    public string Retorno { get; private set; }

    public int? CodConcessionaria { get; set; }
    public int StatusAlertaMsg { get; set; } = 1;
    public string? UserIns { get; set; }
    public int? NumProcesso { get; set; }

    public TabProcessosCom(string conteudoLog, string status, string retorno, int codConcessionaria, int statusAlertaMsg, string userIns, int numProcesso)
    {
        ConteudoLog = conteudoLog;
        DataLog = DateTime.Now;
        Status = status;
        Retorno = retorno;
        CodConcessionaria = codConcessionaria;
        StatusAlertaMsg = 1;
        UserIns = userIns;
        NumProcesso = numProcesso;
    }
}