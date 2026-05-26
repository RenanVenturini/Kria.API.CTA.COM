using Kria.Api.Cta.Com.LIB.Enum;
using Org.BouncyCastle.X509;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kria.Api.Cta.Com.LIB.Ultils.Banco
{
    public static class Query
    {
        public static void VarificarSQLMontado<T>(T obj, List<System.Reflection.PropertyInfo> props, string sql, EDBType tipo)
        {
            string sqlComValores = sql;
            foreach (var p in props)
            {
                var valor = p.GetValue(obj);

                string valorFormatado;

                if (valor == null)
                    valorFormatado = "NULL";
                else if (valor is string || valor is DateTime)
                    valorFormatado = $"'{valor}'";
                else if (valor is bool)
                    valorFormatado = (bool)valor ? "1" : "0";
                else
                    valorFormatado = valor.ToString();

                sqlComValores = sqlComValores.Replace(IdentificacaoParametro(tipo) + p.Name, valorFormatado);
            }

            Console.WriteLine("SQL com valores: " + sqlComValores);
        }

        public static string IdentificacaoParametro(EDBType tipo)
        {
            return tipo switch
            {
                EDBType.Oracle => ":",
                EDBType.MSSqlServer => "@"
            };
        }
    }
}
