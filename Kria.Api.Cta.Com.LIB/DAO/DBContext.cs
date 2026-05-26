using Kria.Api.Cta.Com.LIB.Entidades;
using Kria.Api.Cta.Com.LIB.Interface.DAO;
using Kria.Api.Cta.Com.LIB.Ultils.Appsettings;
using Kria.Lib.BancoDeDados.Fabricas;
using Kria.Lib.BancoDeDados.Interfaces;
using Microsoft.Extensions.Configuration;

namespace Kria.Api.Cta.Com.LIB.DAO
{
    public class DbContext: IDbContext
    {
        public IBancoDeDados ObterConexaoBd()
        {
            var configuration = Settings.ObterAppSettings();
            string connectionString = configuration?.GetConnectionString("DefaultConnection") ?? string.Empty;
            string providerString = configuration?.GetConnectionString("Provider") ?? string.Empty;

            IBancoDeDados bancoDeDados = FabricarBancoDeDados.CriarBancoDeDados(providerString, connectionString);
            return bancoDeDados;
        }

        public Configuracao ObterConfiguracao()
        {
            Configuracao configuracao = new Configuracao();

            var configuration = Settings.ObterAppSettings();
            configuracao.CodOrigem = int.TryParse(configuration?.GetSection("Processo").GetSection("CodOrigem").Value, out int codOrigem) ? codOrigem : null;
            configuracao.CodDetalhe = int.TryParse(configuration?.GetSection("Processo").GetSection("CodDetalhe").Value, out int codDetalhe) ? codDetalhe : null;
            configuracao.CodTipoProcesso = int.TryParse(configuration?.GetSection("Processo").GetSection("CodTipoProcesso").Value, out int codTipoProcesso) ? codTipoProcesso : null;
            configuracao.CodTipoVeiculo = int.TryParse(configuration?.GetSection("Processo").GetSection("CodTipoVeiculo").Value, out int codTipoVeiculo) ? codTipoVeiculo : null;
            configuracao.CodFormaContado = int.TryParse(configuration?.GetSection("Processo").GetSection("CodFormaContado").Value, out int codFormaContado) ? codFormaContado : null;
            configuracao.CodConcessionaria = int.TryParse(configuration?.GetSection("Processo").GetSection("CodConcessionaria").Value, out int codConcessionaria) ? codConcessionaria : null;

            configuracao.CodResp = int.TryParse(configuration?.GetSection("Processo").GetSection("CodResp").Value, out int codResp) ? codResp : null;
            configuracao.CodAreaResp = int.TryParse(configuration?.GetSection("Processo").GetSection("CodAreaResp").Value, out int codAreaResp) ? codAreaResp : null;

            return configuracao;
        }
    }
}