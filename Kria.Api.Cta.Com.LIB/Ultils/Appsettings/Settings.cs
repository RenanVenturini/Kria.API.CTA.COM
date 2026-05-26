using Microsoft.Extensions.Configuration;

namespace Kria.Api.Cta.Com.LIB.Ultils.Appsettings
{
    public static class Settings
    {
        public static IConfiguration ObterAppSettings()
        {
            string projectPath = AppDomain.CurrentDomain.BaseDirectory.Split(new string[] { @"bin\" }, StringSplitOptions.None)[0];
            IConfigurationRoot configuration = new ConfigurationBuilder()
                .SetBasePath(projectPath)
                .AddJsonFile("appsettings.json")
                .Build();

            return configuration;
        }
    }
}
