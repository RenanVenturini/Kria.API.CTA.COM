using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Kria.Api.Cta.Com.LIB.Entidades
{
    public class RespConsultaProceso
    { 
        public string? Estado { get; set; }
        public string? SubEstado { get; set; }
        public string? Descripcion { get; set; }
        public string? FechaEvento { get; set; }
    }
}

