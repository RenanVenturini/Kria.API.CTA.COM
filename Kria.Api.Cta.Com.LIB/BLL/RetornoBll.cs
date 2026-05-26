using Kria.Api.Cta.Com.LIB.Entidades;
using Kria.Api.Cta.Com.LIB.Interface.BLL;
using Microsoft.AspNetCore.Mvc;

namespace Kria.Api.Cta.Com.LIB.BLL;

public class RetornoBll(ILogBll logBll) : IRetornoBll
{
    public ObjectResult RetornoPadrao<TSolicitacao, TAb>(TSolicitacao solicitacao, TAb processo, string mensagemLog = "", string userIns = "")
    {
        var numProcesso = ObterValorPropriedade<int>(processo!, "NumProcesso");
        var codConcessionaria = ObterValorPropriedade<int>(processo!, "CodConcessionaria");
        string concessionaria = ObterValorPropriedadeClass<string>(solicitacao!, "Concessionaria") ?? string.Empty;

        numProcesso = numProcesso == null ? 0 : numProcesso.Value;
        codConcessionaria = codConcessionaria == null ? 0 : codConcessionaria.Value;

        if ((numProcesso is > 0) || !concessionaria.Contains("Concessionaria Não encontrada"))
        {
            return RetornarSucesso(solicitacao, 
                numProcesso.Value, 
                codConcessionaria.Value,
               $"{mensagemLog} Sucesso",
               userIns);
        }
        
        return numProcesso.HasValue
            ? RetornarErro(solicitacao, 
                $"{mensagemLog} Error", (int)codConcessionaria, userIns, (int)numProcesso)
            : RetornarPropriedadeNaoEncontrada(solicitacao, (int)codConcessionaria, userIns, (int)numProcesso);
    }

    public ObjectResult RetornoPadrao<T>(T objeto,string mensagem, string mensagemLog = "", int codConcessionaria = 0, string userIns = "", int numProcesso = 0)
    {
        return CriarResposta(objeto, mensagem, sucesso: true, statusCode: 200, mensagemLog, codConcessionaria, userIns, numProcesso);
    }

    private ObjectResult RetornarPropriedadeNaoEncontrada<TSolicitacao>(TSolicitacao solicitacao, int codConcessionaria, string userIns, int numProcesso)
    {
        var mensagem = "Propriedade 'NumProcesso' não encontrada";
        return CriarResposta<TSolicitacao>(solicitacao, mensagem, sucesso: false, statusCode: 400, mensagem, codConcessionaria, userIns, numProcesso);
    }

    private ObjectResult RetornarErro<TSolicitacao>(TSolicitacao solicitacao, string mensagemLog, int codConcessionaria, string userIns, int numProcesso)
    {
        var mensagem = "Erro ao inserir";
        return CriarResposta(solicitacao, mensagem, sucesso: false, statusCode: 400, mensagemLog, codConcessionaria, userIns, numProcesso);
    }

    private ObjectResult RetornarSucesso<TSolicitacao>(TSolicitacao solicitacao, int numProcesso, int codConcessionaria, string mensagemLog, string userIns)
    {
        DefinirValorPropriedade(solicitacao!, "NumProcesso", numProcesso);
        DefinirValorPropriedade(solicitacao!, "CodConcessionaria", codConcessionaria);

        var mensagem = "Dados inseridos";
        return CriarResposta(solicitacao, mensagem, sucesso: true, statusCode: 200, mensagemLog, codConcessionaria, userIns, numProcesso);
    }

    private ObjectResult CriarResposta<TSolicitacao>(TSolicitacao solicitacao, string mensagem, bool sucesso, int statusCode, string mensagemLog = "", int codConcessionaria = 0, string userIns = "", int numProcesso = 0)
    {
        var resposta = new APIResposta<TSolicitacao>(sucesso, mensagem, solicitacao);
        var retorno = new ObjectResult(resposta) { StatusCode = statusCode };
        RegistrarLog(solicitacao, mensagemLog, statusCode, codConcessionaria, userIns, numProcesso);
        return retorno;
    }

    private void RegistrarLog<TSolicitacao>(TSolicitacao solicitacao, string mensagemLog, int statusCode, int codConcessionaria, string userIns, int numProcesso)
    {
        if (!string.IsNullOrEmpty(mensagemLog))
        {
            logBll.InserirLog(solicitacao!, mensagemLog, statusCode.ToString(), codConcessionaria, 1, userIns, numProcesso);
        }
    }

    private T? ObterValorPropriedade<T>(object obj, string nomePropriedade) where T : struct
    {
        var propriedade = obj.GetType().GetProperty(nomePropriedade);
        if (propriedade != null && propriedade.CanRead && propriedade.GetValue(obj) is T valor)
        {
            return valor;
        }
        return null;
    }

    private T? ObterValorPropriedadeClass<T>(object obj, string nomePropriedade) where T : class
    {
        var propriedade = obj.GetType().GetProperty(nomePropriedade);
        if (propriedade != null && propriedade.CanRead && propriedade.GetValue(obj) is T valor)
        {
            return valor;
        }
        return null;
    }

    private void DefinirValorPropriedade(object obj, string nomePropriedade, object valor)
    {
        var propriedade = obj.GetType().GetProperty(nomePropriedade);
        if (propriedade != null && propriedade.CanWrite)
        {
            propriedade.SetValue(obj, valor);
        }
    }
}
