using Kria.Lib.BancoDeDados.Entidades;
using Kria.Lib.BancoDeDados.Interfaces;
using System;
using System.Diagnostics.Contracts;
using System.Text;
using Kria.Api.Cta.Com.LIB.Entidades;

namespace Kria.Api.Cta.Com.LIB.DAO
{
    public class TAuxClassesProcessosDAO
    {
        private IBancoDeDados _bancoDeDados;
        string _nomeTabela = "TAuxClassesProcessos";
        public TAuxClassesProcessosDAO()
        {
            _bancoDeDados = new DbContext().ObterConexaoBd();
        }

        public List<TAuxClassesProcessos> ObterTAuxClassesProcessos()
        {
            StringBuilder query = new();

            query.Append($@"
                        SELECT
                            CODCLASSEPROCESSO, 
                            CLASSEPROCESSO, 
                            GRUPOCLASSEPROCESSO, 
                            RECLAMACAO, 
                            INFORMACAO, 
                            DENUNCIA, 
                            ELOGIO, 
                            SOLICITACAO, 
                            SUGESTAO, 
                            OUTROS, 
                            RESSARCIMENTO
                        FROM
                           {_nomeTabela}
                        ");
            try
            {

                List<TAuxClassesProcessos> resultado = _bancoDeDados.ObterListaTipada<TAuxClassesProcessos>(query.ToString(), null);

                if (resultado != null)
                    return resultado;
                else
                    return new List<TAuxClassesProcessos>();

            }
            catch (Exception ex)
            {
                throw new Exception("Erro ao VerificaProcesso", ex);
            }
        }

    }
}
