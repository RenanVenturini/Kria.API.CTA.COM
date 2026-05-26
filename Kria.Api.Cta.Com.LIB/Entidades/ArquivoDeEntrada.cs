using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kria.Api.Cta.Com.LIB.Entidades
{
    public class ArquivoDeEntrada
    {
        public int NumProcesso { get; set; }
        public List<IFormFile>? Arquivo { get; set; }
        public DateTime? Data { get; set; }

    }
}