using APIOminibees.API;
using APIOminibees.Context;
using APIOminibees.Repository;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Serilog;
using System;

namespace APIOminibees
{
    public class Program
    {
        public static void Main(string[] args)
        {
            CreateHostBuilder(args).Build().Run();

            Log.Logger = new LoggerConfiguration()
                .CreateLogger();
        }

        public static IHostBuilder CreateHostBuilder(string[] args) =>
            Host.CreateDefaultBuilder(args)
                .UseSerilog((hostingContext, loggerConfiguration) =>
                            loggerConfiguration.ReadFrom.Configuration(hostingContext.Configuration)
                .WriteTo.File("C:/Logs_CM-API/log.txt",
                //LogEventLevel.Error,
                rollingInterval: RollingInterval.Day)
                .WriteTo.Console())
                .ConfigureServices((hostContext, services) =>
                {
                    services.AddHostedService<Worker>();
                    services.AddSingleton<DapperContext>();
                    services.AddSingleton<IProcIntOmniebeesRepository, ProcIntOmniebeesRepository>();
                    services.AddSingleton<IIntPessoaRepository, IntPessoaRepository>();
                    services.AddSingleton<IAPISharpSpring, APISharpSpring>();
                    services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());
                });
    }
}
