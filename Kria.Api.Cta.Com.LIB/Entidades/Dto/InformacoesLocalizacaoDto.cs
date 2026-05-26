using Kria.Lib.Mapeamento.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kria.Api.Cta.Com.LIB.Entidades.Dto
{
    public class InformacoesLocalizacaoDto
    {
        public string? Concessionaria { get; set; }
        public string? Rodovia { get; set; }
        public double Latitude { get; set; }
        public double Longitude { get; set; }
    }
}