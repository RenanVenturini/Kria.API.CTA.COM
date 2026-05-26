using Kria.Api.Cta.Com.LIB.Entidades.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kria.Api.Cta.Com.LIB.Interface.DAO
{
    public interface IConvertString
    {
        public Posicao ToDouble(string latitude, string longitude);
        public bool TryParseLatLon(string latStr, string lonStr, out double lat, out double lon, out string? error);
    }
}
