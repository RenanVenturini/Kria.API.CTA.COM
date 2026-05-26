using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kria.Api.Cta.Com.LIB.Entidades
{
    public class APIResposta<T>
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public T Data { get; set; }

        public APIResposta(bool success, string message, T data)
        {
            Success = success;
            Message = message;
            Data = data;
        }
    }

}
