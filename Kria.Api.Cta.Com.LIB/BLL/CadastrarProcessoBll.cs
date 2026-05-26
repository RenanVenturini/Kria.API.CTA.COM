using Kria.Api.Cta.Com.LIB.Entidades;
using Kria.Api.Cta.Com.LIB.Entidades.Dto;
using Kria.Api.Cta.Com.LIB.Enum;
using Kria.Api.Cta.Com.LIB.Interface.BLL;
using Kria.Api.Cta.Com.LIB.Interface.DAO;
using Kria.Api.Cta.Com.LIB.Mappings;
using Kria.Api.Cta.Com.LIB.Ultils.Appsettings;
using Kria.Api.Cta.Com.LIB.Ultils.Banco;
using Kria.Lib.BancoDeDados.Entidades;
using Kria.Lib.BancoDeDados.Interfaces;
using System.Globalization;
using System.Text;
using System.Text.Json;

namespace Kria.Api.Cta.Com.LIB.BLL;

public class CadastrarProcessoBll(
    ILogDao logDao,
    ITsysCodigosDao tsysCodigosDao,
    ITauxRodoviasDao tauxRodoviasDao,
    IDMLDAO<TabProcessosAb> tabProcessosAb,
    ITAuxDetalhamentoDao tauxDetalhamentoDao,
    IMapeamentoBll mapeamentoBll,
    ITAuxConcessionariasDao tAuxConcessionariasDao,
    IDapper dapperExcutar,
    IDbContext dbContext,
    ILogDisc logDisc,
    IConvertString convertString)
    : ICadastrarProcessoBll
{
    TabProcessosAb novoProcessoAB = new();
    TabPABXProcessos novoProcessoPABXCentralizado = new();
    TAuxConcessionarias concessionarias = new();
    TabUsuarios usuario = new();
    TAuxRodPistas? auxRodPistas = new();
    PistaSentidoRodovia pistaSentidoRodovia = new();
    string connectionString = string.Empty;
    EDBType typeBanco = new();

    public TabProcessosAb Inserir(Solicitacao solicitacao)
    {
        TabProcessosAb? resultado = new();

        if (solicitacao is { Longitude: "", Latitude: "" })
            throw new Exception("Necessário informar a Latitude e Longitude para localizarmos a posição da concessionária.");

        if (CoordenadasInvalidas(solicitacao.Latitude, solicitacao.Longitude))
            throw new Exception("Necessário informar uma latitude e longitude válidas.");

        Posicao? posicao = convertString.ToDouble(solicitacao.Latitude ?? string.Empty, solicitacao.Longitude ?? string.Empty);
        GeoLocalizacaoRodovia dadosGeoLocalizacaoRodovia = mapeamentoBll.DadosGeoLocalizacaoRodovia(posicao.Latitude, posicao.Longitude);
        logDisc.Logar(JsonSerializer.Serialize(dadosGeoLocalizacaoRodovia), "2_CadastrarProcessoBll_Inserir_dadosGeoLocalizacaoRodovia");

        if (dadosGeoLocalizacaoRodovia.posicaoNaRodoviaDto is { CodConcessionaria: not null, CodRodovia: > 0 })
        {
            concessionarias = tAuxConcessionariasDao.Obter(dadosGeoLocalizacaoRodovia.posicaoNaRodoviaDto.CodConcessionaria ?? 0);
            typeBanco = Banco.ObterTipoDeBanco(concessionarias.BDType ?? string.Empty);
            connectionString = MontarStringConnection.Connection(concessionarias);
            novoProcessoAB = GerarNovoProcessoAB(solicitacao, dadosGeoLocalizacaoRodovia);
            novoProcessoPABXCentralizado = GerarNovoProcessoPABXCentralizado(solicitacao);
            novoProcessoAB.CodConcessionaria = concessionarias.CodConcessionaria;

            usuario = ObterUsuarioSolicitacao(solicitacao);
            novoProcessoAB.CodUsuario = usuario.CodUsuario;
            novoProcessoAB.UsuarioID = usuario.NomeUsuario ?? string.Empty;


            logDisc.Logar($"{typeBanco}: {connectionString}", "5_CadastrarProcessoBll_Inserir_typeBanco");
            logDisc.Logar(JsonSerializer.Serialize(novoProcessoAB), "6_CadastrarProcessoBll_Inserir_novoProcessoAB");
            int executado = dapperExcutar.Inserir(novoProcessoAB, typeBanco, connectionString);

            if (executado == 0)
            {
                resultado = tabProcessosAb?.Inserir(novoProcessoAB);
                logDisc.Logar("Inserido no centralizado", "7.1_CadastrarProcessoBll_Inserir_Centralizado");
            }
            else
            {
                resultado = novoProcessoAB;

                var concessionariaLog = concessionarias;
                concessionariaLog.ICON = null!;
                concessionariaLog.ImgPEQ = null!;
                concessionariaLog.ImgMed = null!;
                concessionariaLog.ImgGrande = null!;
                logDisc.Logar(JsonSerializer.Serialize(concessionariaLog), "7.2_CadastrarProcessoBll_Inserir_Concessionaria");
            }

        }
        return resultado ?? new TabProcessosAb();
    }

    private TabPABXProcessos GerarNovoProcessoPABXCentralizado(Solicitacao solicitacao)
    {
        novoProcessoPABXCentralizado = TabPABXProcessosDto.GerarProcesso(solicitacao);
        novoProcessoPABXCentralizado.NumProcesso = ObterProximoIdPABXCentralizado();
        novoProcessoPABXCentralizado.DddID = ObterDdd(solicitacao.TelComercial ?? string.Empty);
        novoProcessoPABXCentralizado.TelefoneID = ObterTelefone(solicitacao.TelComercial ?? string.Empty);
        novoProcessoPABXCentralizado.UserINS = PegarAppSettingsConfig.Obter("Processo", "UsuarioInsersao");
        novoProcessoPABXCentralizado.DataINS = DateTime.Now;

        var auxDetalhamento = ObterCodigoProcessoEDetalhe(novoProcessoAB.CodTipoProcesso, novoProcessoAB.CodDetalhe!);
        novoProcessoPABXCentralizado.CodTipoProcesso = auxDetalhamento.CodTipoProcesso;
        novoProcessoPABXCentralizado.CodDetalhe = auxDetalhamento.CodDetalhe;

        logDisc.Logar(JsonSerializer.Serialize(novoProcessoPABXCentralizado), "1.1GerarNovoProcessoPABXCentralizado__novoProcessoPABXCentralizado");
        return novoProcessoPABXCentralizado;
    }

    private TabProcessosAb GerarNovoProcessoAB(Solicitacao solicitacao, GeoLocalizacaoRodovia dadosGeoLocalizacaoRodovia)
    {
        novoProcessoAB = GerarProcessoSolicitacaoDto.GerarProcesso(solicitacao);
        PegarDadosConfiguracaoProcessoAppSettings();
        novoProcessoAB.NumProcesso = ObterProximoIdProcesso(ESysCodigos.Processos);
        novoProcessoAB.dddID = ObterDdd(solicitacao.TelComercial ?? string.Empty);
        novoProcessoAB.TelefoneID = ObterTelefone(solicitacao.TelComercial ?? string.Empty);
        novoProcessoAB.CodLocal = solicitacao?.Local != null ? ObterCodigoLocal(solicitacao.Local) : null;
        novoProcessoAB.CodRodovia = dadosGeoLocalizacaoRodovia?.posicaoNaRodoviaDto?.CodRodovia ?? null;
        novoProcessoAB.CodSentido = solicitacao?.Sentido != null ? ObterCodigoSentido(solicitacao.Sentido) : null;
        novoProcessoAB!.KM = (int?)dadosGeoLocalizacaoRodovia?.posicaoNaRodoviaDto?.KMMT ?? null;
        var metrosKM = dadosGeoLocalizacaoRodovia?.posicaoNaRodoviaDto?.KMMT ?? 0;
        novoProcessoAB.KMComp = metrosKM > 0 ? (int)((metrosKM - Math.Floor(metrosKM)) * 1000) : 0; // Extrai apenas os metros da fração do KM em Metros
        novoProcessoAB.CodRede = novoProcessoAB.KM != null ? ObterCodigoRede((int)novoProcessoAB.KM) : null;
        novoProcessoAB.CodRodPista = ObterCodigoPistaRodovia(dadosGeoLocalizacaoRodovia!.posicaoNaRodoviaDto!.CodRodovia!, novoProcessoAB!.CodSentido, dadosGeoLocalizacaoRodovia!.posicaoNaRodoviaDto!.KMMT!);


        //// Código comentado porque o método ObterCodigoRodovia seria redundante:
        // o campo CodRodovia já está disponível em dadosGeoLocalizacaoRodovia.
        // Avaliar se há algum cenário em que a chamada ainda faça sentido.
        //novoProcessoAB.CodRodovia = ObterCodigoRodovia(); 

        var auxDetalhamento = ObterCodigoProcessoEDetalhe(novoProcessoAB.CodTipoProcesso, novoProcessoAB.CodDetalhe!);
        novoProcessoAB.CodTipoProcesso = auxDetalhamento.CodTipoProcesso;
        novoProcessoAB.CodDetalhe = auxDetalhamento.CodDetalhe;

        novoProcessoAB.CodTipoVeiculo = solicitacao?.TipoVeiculo != null ? ObterCodigoTipoVeiculo(solicitacao.TipoVeiculo) : novoProcessoAB.CodTipoVeiculo;
        novoProcessoAB.PlacaVeiculo = solicitacao?.Placa?.Replace(" ", "").Replace("-", "").ToUpper() ?? string.Empty;
        novoProcessoAB.MarcaModelo = solicitacao is { Marca: not null, Modelo: not null } ? $"{solicitacao.Marca}|{solicitacao.Modelo}" : "";

        if (novoProcessoAB.MarcaModelo.Length > 30)
        {
            novoProcessoAB.Observacao = $"Marca/Modelo original: {novoProcessoAB.MarcaModelo}. ";
            novoProcessoAB.MarcaModelo = novoProcessoAB.MarcaModelo.Split(" ")[0];
        }

        novoProcessoAB.CidadeVeiculo = solicitacao?.CidadeVeiculo ?? string.Empty;
        novoProcessoAB.CorVeiculo = solicitacao?.CorVeiculo ?? string.Empty;

        if (novoProcessoAB.CorVeiculo.Length > 15)
        {
            novoProcessoAB.Observacao += $"Cor do veículo original: {novoProcessoAB.CorVeiculo}. ";
            novoProcessoAB.CorVeiculo = novoProcessoAB.CorVeiculo.Split(" ")[0];
        }

        novoProcessoAB.CodTipoOcorrencia = solicitacao?.TipoOcorrencia != null ? ObterCodigoTipoOcorrencia(solicitacao.TipoOcorrencia) : null;

        logDisc.Logar(JsonSerializer.Serialize(novoProcessoAB), "3_GerarNovoProcessoAB_TabProcessosAb");
        return novoProcessoAB;
    }

    private TabUsuarios GerarNovoUsuario(Solicitacao solicitacao)
    {
        usuario.CodUsuario = ObterProximoIdUsuario(ESysCodigos.UsuariosSistema);
        usuario.NomeUsuario = solicitacao.Nome ?? string.Empty;
        usuario.Email = solicitacao.Email ?? string.Empty;
        usuario.Sexo = solicitacao.Sexo ?? string.Empty;
        usuario.Logradouro = solicitacao.Logradouro ?? string.Empty;
        usuario.Numero = solicitacao.Numero ?? string.Empty;
        usuario.Complemento = solicitacao.Complemento ?? string.Empty;
        usuario.Cep = solicitacao.CEP ?? string.Empty;
        usuario.Bairro = solicitacao.Bairro ?? string.Empty;
        usuario.Cidade = solicitacao.Cidade ?? string.Empty;
        usuario.Uf = solicitacao.Estado ?? string.Empty;
        usuario.Rg = solicitacao?.TipoDocumento?.Trim().ToUpperInvariant() == "RG" ? solicitacao.NumDocumento : string.Empty;
        usuario.Cpf = solicitacao?.TipoDocumento?.Trim().ToUpperInvariant() == "CPF" ? solicitacao.NumDocumento : string.Empty;
        usuario.Cnh = solicitacao?.TipoDocumento?.Trim().ToUpperInvariant() == "CNH" ? solicitacao.NumDocumento : string.Empty;

        usuario.Ddd0 = ObterDdd(solicitacao?.Celular ?? string.Empty); ;
        usuario.Ddd1 = ObterDdd(solicitacao?.TelComercial ?? string.Empty);
        usuario.Tel0 = ObterTelefone(solicitacao?.Celular ?? string.Empty);
        usuario.Tel1 = ObterTelefone(solicitacao?.TelComercial ?? string.Empty);

        logDisc.Logar(JsonSerializer.Serialize(usuario), "4_CadastrarProcessoBll_Inserir_usuario");
        return usuario;
    }

    private void PegarDadosConfiguracaoProcessoAppSettings()
    {
        var configuracao = dbContext.ObterConfiguracao();

        if (novoProcessoAB.CodTipoProcesso == null && novoProcessoAB.CodDetalhe == null)
        {
            novoProcessoAB.CodTipoProcesso = configuracao.CodTipoProcesso;
            novoProcessoAB.CodDetalhe = configuracao.CodDetalhe;
        }

        novoProcessoAB.CodOrigemProc = configuracao.CodOrigem;
        novoProcessoAB.CodConcessionaria = configuracao.CodConcessionaria;
        novoProcessoAB.CodResp = configuracao.CodResp;
        novoProcessoAB.CodAreaResp = configuracao.CodAreaResp;
        novoProcessoAB.CodUsuario = configuracao.CodUsuario;
        novoProcessoAB.CodFormaContato = configuracao.CodFormaContado;
        novoProcessoAB.CodTipoVeiculo = configuracao.CodTipoVeiculo;
    }

    private TAuxDetalhamento ObterCodigoProcessoEDetalhe(int? codProcesso, int? codDetalhe) => tauxDetalhamentoDao.ObterCodigoDetalheProcesso(codProcesso, codDetalhe);

    private int NovoIdPABXCentralizado(int maxId)
    {
        var novoId = maxId.ToString() + "99";
        return Convert.ToInt32(novoId);
    }

    private int NovoIdProcesso(int maxId, int codConcessionaria)
    {
        var novoId = maxId.ToString() + codConcessionaria.ToString("D2");
        return Convert.ToInt32(novoId);
    }

    private int ObterProximoIdPABXCentralizado()
    {
        var idProcesso = tsysCodigosDao.ObterUltimoId(ESysCodigos.Processos.ToString());
        var novoIdAtualizado = tsysCodigosDao.AtualizarUltimoId(idProcesso + 1, ESysCodigos.Processos.ToString());
        var novoIdFormatado = NovoIdPABXCentralizado(novoIdAtualizado);
        return novoIdFormatado;
    }
    private int ObterProximoIdUsuario(ESysCodigos Codigo) => GerarId(Codigo);
    private int ObterProximoIdProcesso(ESysCodigos Codigo) => NovoIdProcesso(GerarId(Codigo), concessionarias.CodConcessionaria);


    private int GerarId(ESysCodigos Codigo)
    {
        IEnumerable<TsysCodigos> resultado = dapperExcutar.Selecionar<TsysCodigos>(
            @$"SELECT ProxCod FROM {nameof(TsysCodigos)} WHERE Codigo = '{Codigo}'",
            typeBanco,
            connectionString
        );

        if (resultado == null || !resultado.Any() || resultado.FirstOrDefault()?.ProxCod == 0)
            throw new InvalidOperationException("Sem resultados para a consulta e proximo id null");

        int idTabela = resultado.FirstOrDefault()!.ProxCod + 1;

        var novoIdAtualizado = dapperExcutar.Atualizar(
            @$"UPDATE {typeof(TsysCodigos).Name} SET {nameof(TsysCodigos.ProxCod)} = {idTabela} WHERE Codigo = '{Codigo}'",
            typeBanco,
            connectionString);

        if (novoIdAtualizado == 0)
            throw new InvalidOperationException("Erro ao atualizar proximo codigo ObterProximoIdTabela::TsysCodigos");
        return idTabela;
    }

    private string ObterDdd(string telefone) => UtilBLL.ObterDDD(telefone);
    private string ObterTelefone(string telefone) => UtilBLL.ObterTelefone(telefone);
    private int ObterCodigoRodovia() => tauxRodoviasDao.ObterNumeroDaRodovia("OUTRAS").CodRodovia;

    public static bool CoordenadasInvalidas(string? latitude, string? longitude)
    {
        latitude = latitude?.Replace(',', '.');
        longitude = longitude?.Replace(',', '.');

        return !double.TryParse(latitude, NumberStyles.Float, CultureInfo.InvariantCulture, out var lat) || lat is < -90 or > 90
            || !double.TryParse(longitude, NumberStyles.Float, CultureInfo.InvariantCulture, out var lon) || lon is < -180 or > 180;
    }

    private TabUsuarios ObterUsuarioSolicitacao(Solicitacao solicitacao)
    {
        if (solicitacao is { Nome: not null, Email: not null, Sexo: not null, Celular: not null })
        {
            IEnumerable<TabUsuarios> usuariosConcessionaria = dapperExcutar.Selecionar<TabUsuarios>(
                @$"SELECT * FROM {nameof(TabUsuarios)} WHERE LOWER(Email) = TRIM(LOWER('{solicitacao.Email}')) AND LOWER(NomeUsuario) = TRIM(LOWER('{solicitacao.Nome}'))",
                typeBanco,
                connectionString
            );
            if (!usuariosConcessionaria.Any())
            {
                usuario = GerarNovoUsuario(solicitacao);
                dapperExcutar.Inserir(usuario, typeBanco, connectionString);
            }
            else
            {
                usuario.CodUsuario = usuariosConcessionaria.First().CodUsuario;
                usuario.NomeUsuario = usuariosConcessionaria.First().NomeUsuario;
            }
        }

        return usuario;
    }

    public int? ObterCodigoPistaRodovia(int codRodovia, int? codSentido, double kmMT)
    {
        var km = kmMT.ToString(System.Globalization.CultureInfo.InvariantCulture);

        StringBuilder query = new();
        query.Append(@$"SELECT {nameof(TAuxRodPistas)}.* FROM {nameof(TAuxRodPistas)}, {nameof(TAuxRodovias)} ");
        query.Append(@$"WHERE {nameof(TAuxRodPistas)}.CodRodovia={nameof(TAuxRodovias)}.CodRodovia ");
        query.Append(@$"AND CodRodPista IN (SELECT CodRodPista FROM {nameof(TAuxRodPistasTrechos)} ");
        query.Append(@$"WHERE CodRodPista IN (SELECT CodRodPista FROM {nameof(TAuxRodPistas)} WHERE CodRodovia = {codRodovia}) ");
        query.Append(@$"AND {km} >= KMTrechoIni And {km} <= KMTrechoFim) ");

        try
        {
            int? sentidoAmbos = dapperExcutar.SelecionarUnico($"SELECT SentidoAmbos FROM TAuxSentidos WHERE CodSentido={codSentido}", typeBanco, connectionString) as int?;

            if (sentidoAmbos != -1)
            {
                query.Append($@"AND ( (CodSentAsc = {codSentido} and TemSentAsc<>0) or (CodSentDesc={codSentido} and TemSentDesc<>0)) ");
            }

            return dapperExcutar.Selecionar<TAuxRodPistas>(query.ToString(), typeBanco, connectionString).FirstOrDefault()?.CodRodPista ?? 0;
        }
        catch (Exception ex)
        {
            logDisc.Logar($"{DateTime.Now} Erro ao obter pista da rodovia: Cód. Rodovia: {codRodovia}, Cód. Sentido: {codSentido}, kmMT: {kmMT} ", "Erro ao obter a pista da rodovia.");
            throw new Exception("Erro ao obter lista de pistas da rodovia por rodovia, sentido e quilometro", ex);
        }
    }

    private int? ObterCodigoTipoVeiculo(string tipoVeiculoSolicitacao)
    {
        IEnumerable<TAuxTiposVeiculos> tiposVeiculos = dapperExcutar.Selecionar<TAuxTiposVeiculos>(
            $"SELECT * FROM {nameof(TAuxTiposVeiculos)} WHERE TRIM(UPPER(TipoVeiculo)) = '{tipoVeiculoSolicitacao.Trim().ToUpper()}'",
            typeBanco,
            connectionString
        );

        return tiposVeiculos.Any() ? tiposVeiculos.First().CodTipoVeiculo : null;
    }

    private int? ObterCodigoLocal(string localSolicitacao)
    {
        if (!LocaisMapping.Mapa.TryGetValue(localSolicitacao.Trim(), out var valorPadronizado))
            return null;

        var locais = dapperExcutar.Selecionar<TAuxLocais>(
            $"SELECT * FROM {nameof(TAuxLocais)}",
            typeBanco,
            connectionString
        );

        return locais.FirstOrDefault(x => x.CodLocal == valorPadronizado)?.CodLocal;
    }

    private int? ObterCodigoTipoOcorrencia(string tipoOcorrencia)
    {
        if (!TiposOcorrenciasMapping.TiposOcorrencias.TryGetValue(tipoOcorrencia.Trim(), out var valorPadronizado))
            return null;

        var tiposOcorrencias = dapperExcutar.Selecionar<TAuxTiposOcorrencias>(
            $"SELECT * FROM {nameof(TAuxTiposOcorrencias)}",
            typeBanco,
            connectionString
        );

        return tiposOcorrencias.FirstOrDefault(x => x.TipoOcorrencia?.Trim().ToUpper() == valorPadronizado.ToUpper())?.CodTipoOcorrencia;
    }

    private int? ObterCodigoSentido(string sentidoSolicitacao)
    {
        IEnumerable<TAuxSentidos> auxSentidos = dapperExcutar.Selecionar<TAuxSentidos>(
            $"SELECT * FROM {nameof(TAuxSentidos)} WHERE TRIM(UPPER(Sentido)) = '{sentidoSolicitacao.Trim().ToUpper()}'",
            typeBanco,
            connectionString
        );

        return auxSentidos.Any() ? auxSentidos.First().CodSentido : null;
    }

    private int? ObterCodigoRede(int KMInicial)
    {
        IEnumerable<TAuxTrechosRedes> auxTrechosRedes = dapperExcutar.Selecionar<TAuxTrechosRedes>(
            $"SELECT * FROM {nameof(TAuxTrechosRedes)} WHERE KMINICIAL <= {Convert.ToDecimal(KMInicial)} AND KMFINAL >= {Convert.ToDecimal(KMInicial)}",
            typeBanco,
            connectionString
        );

        return auxTrechosRedes.Any() ? auxTrechosRedes.First().CodRede : null;
    }

}