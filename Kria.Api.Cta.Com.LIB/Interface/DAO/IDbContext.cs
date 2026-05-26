using Kria.Api.Cta.Com.LIB.Entidades;
using Kria.Lib.BancoDeDados.Interfaces;

namespace Kria.Api.Cta.Com.LIB.Interface.DAO
{
    public interface IDbContext
    {
        public IBancoDeDados ObterConexaoBd();
        public Configuracao ObterConfiguracao();
    }
}
