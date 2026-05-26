using Kria.Api.Cta.Com.LIB.Entidades;
using Kria.Lib.BancoDeDados.Entidades;
using Kria.Lib.BancoDeDados.Interfaces;
using System.Diagnostics;
using System.Diagnostics.Contracts;
using System.Text;

namespace Kria.Api.Cta.Com.LIB.DAO
{
    public class TSysVariaveisDAO
    {
        private IBancoDeDados _bancoDeDados;
        string _nomeTabela = "TSysVariaveis";
        public TSysVariaveisDAO()
        {
            _bancoDeDados = new DbContext().ObterConexaoBd();
        }

        public string Variavel(string NomeVariavel, object ValorPadrao)
        {
            StringBuilder query = new();
            query.Append($@"
                    SELECT Valor 
                    FROM TSysVariaveis 
                    WHERE upper(Variavel) = :nome ");

            try
            {
                List<ParametroBD> parametros = new(){
                    new ParametroBD(":nome", NomeVariavel.ToUpper()),
                };

                var resultado = _bancoDeDados.ObterUnicoValor(query.ToString(), parametros, 0);

                if (int.Parse(resultado?.ToString() ?? "0") != 0)
                {
                    return resultado?.ToString() ?? "";
                }
                else
                {
                    return ValorPadrao?.ToString() ?? "";
                }

            }
            catch (Exception ex)
            {
                throw new Exception("Erro ao Obter Codigos!", ex);
            }
        }

    }
}
