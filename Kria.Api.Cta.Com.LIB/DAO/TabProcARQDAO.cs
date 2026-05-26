using Kria.Lib.BancoDeDados.Entidades;
using Kria.Lib.BancoDeDados.Interfaces;
using System.Text;
using Kria.Api.Cta.Com.LIB.Entidades;

namespace Kria.Api.Cta.Com.LIB.DAO
{
    public class TabProcARQDAO
    {
        private IBancoDeDados _bancoDeDados;
        string _nomeTabela = "TabProcARQ";

        public TabProcARQDAO()
        {
            _bancoDeDados = new DbContext().ObterConexaoBd();
        }

        public int ObterNumARQ(int? NumProcesso, string ProcAB)
        {
            int NumARQ = 0;
            StringBuilder query = new();
            query.Append($"SELECT Max(NumARQ) FROM {_nomeTabela}{ProcAB}");
            query.Append(" WHERE Numprocesso = ?Numprocesso ");

            try
            {
                List<ParametroBD> parametros = new()
                {
                    new ParametroBD("?Numprocesso", NumProcesso)
                };

                var resultado = _bancoDeDados.ObterUnicoValor(query.ToString(), parametros, 0);
                if (!string.IsNullOrEmpty(resultado?.ToString()))
                {
                    NumARQ = Convert.ToInt32(resultado?.ToString());
                    NumARQ += 1;
                }
                else
                {
                    NumARQ += 1;
                }

                return NumARQ;
            }
            catch (Exception ex)
            {
                throw new Exception("Erro ao ObterNumARQ", ex);
            }
        }

        public int InserirProcArq(TabProcARQ? ProcARQ, string? ProcAB)
        {
            string Tabela = $"{_nomeTabela}{ProcAB}";

            try
            {
                return _bancoDeDados.InserirTipado<TabProcARQ>(Tabela, ProcARQ);
            }
            catch (Exception ex)
            {
                throw new Exception("Erro ao InserirProcArq", ex);
            }
        }
    }
}