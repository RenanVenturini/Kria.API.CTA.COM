using Kria.Api.Cta.Com.LIB.Interface.DAO;
using Kria.Api.Cta.Com.LIB.Ultils.Appsettings;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kria.Api.Cta.Com.LIB.Ultils.Log
{
    public class LogDisc : ILogDisc
    {
        private string diretorioLogs = AppDomain.CurrentDomain.BaseDirectory + "Logs";

        private void SalvarEmDisco(string obj, string titulo)
        {
            string caminhoArquivo = Path.Combine(diretorioLogs, $"{DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss")}_{titulo}.txt");
            File.WriteAllText(caminhoArquivo, obj);
        }

        private void CriarLog()
        {
            if (!Directory.Exists(diretorioLogs))
            {
                Directory.CreateDirectory(diretorioLogs);
            }
        }
        public void Logar(string obj, string titulo)
        {
            var gerarLog = PegarAppSettingsConfig.Obter("Processo", "GerarLog");
            if (gerarLog.ToUpper() == "SIM")
            {
                CriarLog();
                SalvarEmDisco(obj, titulo);
            }
        }

    }
}
