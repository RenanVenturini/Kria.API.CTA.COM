using Kria.Api.Cta.Com.LIB.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kria.Api.Cta.Com.LIB.Ultils.Banco;

public static class Banco
{
    public static EDBType ObterTipoDeBanco(string provider)
    {
        return provider switch
        {
            "Oracle" => EDBType.Oracle,
            "MSSqlServer" => EDBType.MSSqlServer,
            _ => throw new NotSupportedException($"Provider '{provider}' não suportado.")
        };
    }
}
