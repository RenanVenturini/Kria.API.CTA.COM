using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kria.Api.Cta.Com.LIB.Mappings
{
    public static class LocaisMapping
    {
        public static readonly Dictionary<string, int> Mapa = new()
        {
            // Local da Ocorrência (Enviado do ChatBot), Código do Local (KCOR)
            { "Faixa Principal", 0 }, // Principal
            { "Acostamento", 1 }, //Acostamento
            { "Canteiro Central", 9 }, // Canteiro Central
            { "Via Marginal", 3} // Marginal
        };
    }
}
