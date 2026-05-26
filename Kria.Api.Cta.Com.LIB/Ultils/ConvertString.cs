using Kria.Api.Cta.Com.LIB.Entidades.Dto;
using Kria.Api.Cta.Com.LIB.Interface.DAO;
using Kria.Api.Cta.Com.LIB.Ultils.Log;
using System.Globalization;
using System.Text.Json;

namespace Kria.Api.Cta.Com.LIB.Ultils;

public class ConvertString(ILogDisc logDisc) : IConvertString
{
    private static readonly CultureInfo[] Cultures =
       {
            CultureInfo.InvariantCulture,
            new CultureInfo("pt-BR")
    };

    public Posicao ToDouble(string latitude, string longitude)
    {
        latitude = latitude.Replace(".", ",");
        longitude = longitude.Replace(".", ",");
        
        Posicao possicao = new Posicao();
        try
        {
            if (double.TryParse(latitude, out double lat) && double.TryParse(longitude, out double lon))
            {
                possicao.Latitude =  lat;
                possicao.Longitude = lon;
                logDisc.Logar(JsonSerializer.Serialize(possicao), "1.2_ConvertString_ToDouble_possicao");
                return possicao;
            }
        }
        catch (Exception e)
        {
            logDisc.Logar($"latitude: {latitude} longitude: {longitude}", "1.3_ConvertString_ToDouble_TryCatch");
            throw new Exception("Erro ao converter string para double: " + e.Message);
        }

        return possicao;
    }

    public bool TryParseLatLon(string latStr, string lonStr, out double lat, out double lon, out string? error)
    {
        lat = lon = 0;
        error = null;

        var styles = NumberStyles.Float | NumberStyles.AllowLeadingSign;

        bool okLat = TryParseNumber(latStr, out lat) && lat >= -90 && lat <= 90;
        bool okLon = TryParseNumber(lonStr, out lon) && lon >= -180 && lon <= 180;

        if (!okLat || !okLon)
        {
            error = $"Parâmetros inválidos. lat='{latStr}', lon='{lonStr}'";
            return false;
        }
        return true;

        bool TryParseNumber(string s, out double value)
        {
            s = s?.Trim() ?? "";
            // tenta Invariant e pt-BR; tenta também normalizar vírgula e ponto
            foreach (var c in Cultures)
                if (double.TryParse(s, styles, c, out value)) return true;

            var sDot = s.Replace(',', '.');
            foreach (var c in Cultures)
                if (double.TryParse(sDot, styles, c, out value)) return true;

            value = 0;
            return false;
        }
    }
}