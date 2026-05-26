using Kria.Api.Cta.Com.LIB.Entidades.Dto;
using Kria.Api.Cta.Com.LIB.Interface.DAO;

namespace Kria.Api.Cta.Com.LIB.Ultils;

public class GeoLocalizacaoLatLongUltils : IGeoLocalizacaoLatLongUltils
{
    private double _latitudeMinima = double.MaxValue;
    private double _latitudeMaxima = double.MinValue;
    private double _longitudeMinima = double.MaxValue;
    private double _longitudeMaxima = double.MinValue;

    public List<ArestaMapa> ListaDeArestas { get; set; } = new();

    public double LatitudeCentral => (_latitudeMaxima + _latitudeMinima) / 2.0;
    public double LongitudeCentral => (_longitudeMaxima + _longitudeMinima) / 2.0;

    public GeoLocalizacaoLatLongUltils(ITAuxGpsDao tAuxGpsDao)
    {
        var auxGpsList = tAuxGpsDao.ObterPossicaoGpsRodovia();

        ArestaMapa arestaAtual = null;
        double maiorDistancia = 0.0;

        foreach (var auxGps in auxGpsList)
        {
            if (arestaAtual == null || arestaAtual.CodRodovia != auxGps.CodRodovia || arestaAtual.CodSentido != auxGps.CodSentido)
            {
                arestaAtual = CriarArestaInicial(auxGps);
            }
            else
            {
                AtualizarArestaFinal(arestaAtual, auxGps);
                AtualizarExtremos(arestaAtual);

                double distancia = CalcularDistancia(arestaAtual.LatitudeInicial, arestaAtual.LongitudeInicial,
                                                     arestaAtual.LatitudeFinal, arestaAtual.LongitudeFinal);

                if (distancia > maiorDistancia)
                    maiorDistancia = distancia;

                ListaDeArestas.Add(arestaAtual);
                arestaAtual = CriarArestaInicial(auxGps);
            }
        }

        if (arestaAtual != null && !ListaDeArestas.Contains(arestaAtual))
        {
            arestaAtual.KmMtFinal = arestaAtual.KmMtInicial;
            arestaAtual.LatitudeFinal = arestaAtual.LatitudeInicial;
            arestaAtual.LongitudeFinal = arestaAtual.LongitudeInicial;
            AtualizarExtremos(arestaAtual);
            ListaDeArestas.Add(arestaAtual);
        }
    }

    private ArestaMapa CriarArestaInicial(TauxMapemanetoGpsDto dto)
    {
        return new ArestaMapa
        {
            CodRodovia = dto.CodRodovia,
            CodSentido = dto.CodSentido,
            KmMtInicial = (float)(dto.KM + dto.MT / 1000),
            AngINI = dto.AngIni0.HasValue ? dto.AngIni0.Value : 1.0,
            LatitudeInicial = dto.Latitude ,
            LongitudeInicial = dto.Longitude ,
            CodSentidoAsc = dto.CodSentAsc,
            CodSentidoDesc = dto.CodSentDesc,
            CodConcessionaria = dto.CodConcessionaria,
            SiglaRodovia = dto.SiglaRodovia,
            Concessionaria = dto.Concessionaria
        };
    }

    private void AtualizarArestaFinal(ArestaMapa aresta, TauxMapemanetoGpsDto dto)
    {
        aresta.KmMtFinal = (float)(dto.KM + dto.MT / 1000);
        aresta.LatitudeFinal = dto.Latitude;
        aresta.LongitudeFinal = dto.Longitude;
    }

    private void AtualizarExtremos(ArestaMapa aresta)
    {
        _latitudeMinima = Math.Min(_latitudeMinima, Math.Min(aresta.LatitudeInicial, aresta.LatitudeFinal));
        _latitudeMaxima = Math.Max(_latitudeMaxima, Math.Max(aresta.LatitudeInicial, aresta.LatitudeFinal));
        _longitudeMinima = Math.Min(_longitudeMinima, Math.Min(aresta.LongitudeInicial, aresta.LongitudeFinal));
        _longitudeMaxima = Math.Max(_longitudeMaxima, Math.Max(aresta.LongitudeInicial, aresta.LongitudeFinal));
    }

    private double CalcularDistancia(double lat1, double lon1, double lat2, double lon2)
    {
        return Math.Sqrt(Math.Pow(lat2 - lat1, 2) + Math.Pow(lon2 - lon1, 2));
    }

    public GeoLocalizacaoDto ConverterPosicaoRodoviaParaGeolocalizacao(PosicaoNaRodoviaDto posicao)
    {
        var resultado = new GeoLocalizacaoDto(0.0, 0.0) { PosicaoCalculada = false };

        var aresta = ListaDeArestas.FirstOrDefault(p =>
            p.CodRodovia == posicao.CodRodovia &&
            p.CodSentido == posicao.CodSentido &&
            posicao.KMMT >= p.KmMtInicial && posicao.KMMT <= p.KmMtFinal);

        if (aresta == null)
            return resultado;

        float fator = (float)((posicao.KMMT - aresta.KmMtInicial) / (aresta.KmMtFinal - aresta.KmMtInicial));

        resultado.Latitude = aresta.LatitudeInicial + (aresta.LatitudeFinal - aresta.LatitudeInicial) * fator;
        resultado.Longitude = aresta.LongitudeInicial + (aresta.LongitudeFinal - aresta.LongitudeInicial) * fator;
        resultado.AngINI = aresta.AngINI;
        resultado.PosicaoCalculada = true;

        return resultado;
    }

    public PosicaoNaRodoviaDto ConverterGeoLocalizacaoParaPosicaoRodovia(GeoLocalizacaoDto geo)
    {
        var resultado = new PosicaoNaRodoviaDto { PosicaoCalculada = false };

        double menorDistancia = double.MaxValue;
        ArestaMapa melhorAresta = null;

        foreach (var aresta in ListaDeArestas)
        {
            double distancia = CalcularDistanciaMinimaEntrePontoESegmento(geo, aresta);
            if (distancia < menorDistancia && distancia < geo.DistanciaMinima)
            {
                menorDistancia = distancia;
                melhorAresta = aresta;
                
            }
        }

        if (melhorAresta == null)
            return resultado;

        double comprimentoAresta = CalcularDistancia(
            melhorAresta.LatitudeInicial, melhorAresta.LongitudeInicial,
            melhorAresta.LatitudeFinal, melhorAresta.LongitudeFinal);

        double distanciaAteInicio = CalcularDistancia(
            melhorAresta.LatitudeInicial, melhorAresta.LongitudeInicial,
            geo.Latitude, geo.Longitude);

        float fator = (float)(distanciaAteInicio / comprimentoAresta);

        resultado.KMMT = melhorAresta.KmMtInicial + (melhorAresta.KmMtFinal - melhorAresta.KmMtInicial) * fator;
        resultado.CodRodovia = melhorAresta.CodRodovia;
        resultado.CodSentido = melhorAresta.CodSentido;
        resultado.CodRodPista = melhorAresta.CodRodPista;
        resultado.CodConcessionaria = melhorAresta.CodConcessionaria;
        resultado.SiglaRodovia = melhorAresta.SiglaRodovia;
        resultado.Concessionaria = melhorAresta.Concessionaria;
        resultado.PosicaoCalculada = true;

        return resultado;
    }

    private double CalcularDistanciaMinimaEntrePontoESegmento(GeoLocalizacaoDto ponto, ArestaMapa aresta)
    {
        double x1 = aresta.LongitudeInicial;
        double y1 = aresta.LatitudeInicial;
        double x2 = aresta.LongitudeFinal;
        double y2 = aresta.LatitudeFinal;
        double x0 = ponto.Longitude;
        double y0 = ponto.Latitude;

        // Vetores
        double dx = x2 - x1;
        double dy = y2 - y1;

        // Se a aresta é um ponto
        if (dx == 0 && dy == 0)
        {
            return Math.Sqrt(Math.Pow(x0 - x1, 2) + Math.Pow(y0 - y1, 2));
        }

        // Projeção escalar do ponto no segmento (t = [0,1])
        double t = ((x0 - x1) * dx + (y0 - y1) * dy) / (dx * dx + dy * dy);

        if (t < 0)
        {
            // Mais próximo do ponto inicial
            return Math.Sqrt(Math.Pow(x0 - x1, 2) + Math.Pow(y0 - y1, 2));
        }
        else if (t > 1)
        {
            // Mais próximo do ponto final
            return Math.Sqrt(Math.Pow(x0 - x2, 2) + Math.Pow(y0 - y2, 2));
        }
        else
        {
            // Projeção dentro do segmento
            double xp = x1 + t * dx;
            double yp = y1 + t * dy;
            return Math.Sqrt(Math.Pow(x0 - xp, 2) + Math.Pow(y0 - yp, 2));
        }
    }

    public double CalculaDistanciaEmMetros(double latitudeInicial, double longitudeInicial, double latitudeFinal, double longitudeFinal)
    {
        double distancia = CalcularDistancia(latitudeInicial, longitudeInicial, latitudeFinal, longitudeFinal);
        return distancia * 60.0 * 1.1515 * 1.609344 * 1000.0;
    }

    public double CalculaDistanciaEmKM(double latitudeInicial, double longitudeInicial, double latitudeFinal, double longitudeFinal)
    {
        double distancia = CalcularDistancia(latitudeInicial, longitudeInicial, latitudeFinal, longitudeFinal);
        return distancia * 60.0 * 1.1515 * 1.609344;
    }
}
