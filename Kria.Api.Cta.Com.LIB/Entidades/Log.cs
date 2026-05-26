using System;

namespace Kria.Api.Cta.Com.LIB.Entidades
{
    public class Log
    {
        public string ConteudoLog { get; set; }
        public DateTime DataLog { get; set; }
        public string Status { get; set; }

        public Log(string conteudoLog, string status)
        {
            ConteudoLog = conteudoLog;
            DataLog = DateTime.Now;
            Status = status;
        }
    }
}
