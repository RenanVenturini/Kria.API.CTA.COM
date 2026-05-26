using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kria.Api.Cta.Com.LIB.Mappings
{
    public class TiposOcorrenciasMapping
    {
        public static readonly Dictionary<string, string> TiposOcorrencias = new()
        {
            // Desição da Ocorrência(Enviado do ChatBot), Tipo de Ocorrência (KCOR)
            { "Pane Mecânica", "p07" },
            { "Acidente", "2" },
            { "Animal na Rodovia", "i03" },
            { "Objeto na Pista", "i07" }
        };
    }
}
