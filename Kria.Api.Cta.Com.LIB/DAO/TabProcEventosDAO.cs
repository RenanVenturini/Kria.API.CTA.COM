using Kria.Lib.BancoDeDados.Entidades;
using Kria.Lib.BancoDeDados.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Kria.Api.Cta.Com.LIB.Entidades;

namespace Kria.Api.Cta.Com.LIB.DAO
{
    public class TabProcEventosDAO
    {
        private IBancoDeDados _bancoDeDados;
        string _nomeTabela = "TabProcEventos";

        public TabProcEventosDAO()
        {
            _bancoDeDados = new DbContext().ObterConexaoBd();
        }

        public int ObterMaxNumEvento(int NumProcesso, string ProcAB = "AB")
        {
            StringBuilder query = new();
            query.Append($@"
                        SELECT 
                            CASE 
                                WHEN MAX(TO_CHAR(NumEvento)) IS NULL THEN '0'
                                ELSE TO_CHAR(MAX(NumEvento))
                            END AS NumEvento
                        FROM {_nomeTabela}{ProcAB} 
                        WHERE NumProcesso = :Numprocesso ");

            try
            {
                List<ParametroBD> parametros = new()
                {
                    new ParametroBD(":Numprocesso", NumProcesso)
                };

                var resultado = _bancoDeDados.ObterUnicoValor(query.ToString(), parametros, 0);

                return Int32.Parse(resultado?.ToString() ?? "0");

            }
            catch (Exception ex)
            {
                throw new Exception("Erro ao ObterMaxNumEvento", ex);
            }
        }

        public List<TabProcEventos> ObterEvento(int NumProcesso, string CodEvento, string ProcAB)
        {
            var query = new StringBuilder();
            query.Append("SELECT * FROM ");
            query.Append(_nomeTabela).Append(ProcAB);
            query.Append(" WHERE NumProcesso = ?NumProcesso AND CodEvento = ?CodEvento");

            var sql = query.ToString();

            try
            {
                List<ParametroBD> parametros = new()
                {
                    new ParametroBD("?Numprocesso", NumProcesso),
                    new ParametroBD("?CodEvento", CodEvento)
                };

                return _bancoDeDados.ObterListaTipada<TabProcEventos>(query.ToString(), parametros);
            }
            catch (Exception ex)
            {
                throw new Exception("Erro ao ObterEvento", ex);
            }
        }
        public int InserirTabProcEventos(TabProcEventosAb EventoProcesso, string ProcAB = "AB")
        {
            string Tabela = $"{_nomeTabela}{ProcAB}";

            try
            {
                return _bancoDeDados.InserirTipado<TabProcEventosAb>(Tabela, EventoProcesso);
            }
            catch (Exception ex)
            {
                throw new Exception($"Erro ao InserirProcesso", ex);
            }
        }
    }
}
