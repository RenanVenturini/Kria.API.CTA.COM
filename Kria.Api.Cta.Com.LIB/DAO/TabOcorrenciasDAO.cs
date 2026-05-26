using Kria.Lib.BancoDeDados.Entidades;
using Kria.Lib.BancoDeDados.Interfaces;
using System.Text;

namespace Kria.Api.Cta.Com.LIB.DAO
{
    public class TabOcorrenciasDAO
    {
        private IBancoDeDados _bancoDeDados;
        string _nomeTabela = "TabOcorrencias";

        public TabOcorrenciasDAO()
        {
            _bancoDeDados = new DbContext().ObterConexaoBd();
        }

        public bool VerificaOcorrencia(int NumOcorrencia, DateTime DataOcorrencia, string ProcAB)
        {
            StringBuilder query = new();
            query.Append($"SELECT * FROM {_nomeTabela}{ProcAB}");
            query.Append(" WHERE NumOcorrencia = ?NumOcorrencia and ");
            query.Append("DataOcorrencia = ?DataOcorrencia ");

            try
            {
                List<ParametroBD> parametros = new()
                {
                    new ParametroBD("?NumOcorrencia", NumOcorrencia),
                     new ParametroBD("?DataOcorrencia", DataOcorrencia)
                };

                var resultado = _bancoDeDados.ObterUnicoValor(query.ToString(), parametros, "");

                return string.IsNullOrEmpty(resultado?.ToString());

            }
            catch (Exception ex)
            {
                throw new Exception("Erro ao VerificaOcorrencia", ex);
            }
        }
    }
}
