using Kria.Api.Cta.Com.LIB.Entidades.Dto;

namespace Kria.Api.Cta.Com.LIB.Ultils;

public class KmMt
{
    public static KmMtDto Converte(double pkmmt)
    {
        return new()
        {
            Km = (int)pkmmt
        };
    }
}