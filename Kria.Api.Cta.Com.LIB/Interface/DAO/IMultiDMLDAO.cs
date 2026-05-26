using Kria.Lib.BancoDeDados.Entidades;

namespace Kria.Api.Cta.Com.LIB.Interface.DAO
{
    public interface IMultiDMLDAO<T>
    {
        bool ComandoExecutadoComSucesso { get; }

        T Inserir(T registro, List<string>? camposParaIgnorar = null);
        int Inserir(string nomeTabela, T registro, List<string>? camposParaIgnorar = null);
        int Atualizar(T registro, List<ParametroBD> parametros, List<string>? camposParaIgnorar = null);
        int Atualizar(string nomeTabela, T registro, List<ParametroBD> parametros, List<string>? camposParaIgnorar = null);

        int Excluir(string nomeTabela, List<ParametroBD> parametrosWhere);

        List<string> ObterListaDeCamposParaIgnorar(T registro, List<string>? listaDeCamposParaManter);
    }
}

