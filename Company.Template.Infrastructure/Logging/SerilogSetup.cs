using Serilog;
using Microsoft.Extensions.Configuration;

namespace Company.Template.Infrastructure.Logging
{
    public static class SerilogSetup
    {
        public static void ConfigureLogging(IConfiguration configuration)
        {
            Log.Logger = new LoggerConfiguration()
                .ReadFrom.Configuration(configuration)
                .Enrich.FromLogContext()
                .CreateLogger();
        }
    }
}