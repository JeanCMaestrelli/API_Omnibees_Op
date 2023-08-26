using APIOminibees;
using APIOminibees.API;
using APIOminibees.Context;
using APIOminibees.Repository;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Serilog;
using System;


var configuration = new ConfigurationBuilder().AddJsonFile($"appsettings.json");
var config = configuration.Build(); 
//var logPath = config.GetRequiredSection("LogPath").Value;
var services = new ServiceCollection();

Log.Logger = new LoggerConfiguration()
    .WriteTo.File("C:/Logs_CM-API/log.txt", rollingInterval: RollingInterval.Day)
    .MinimumLevel.Information()
    .CreateLogger();

services.AddLogging(configure => configure.AddSerilog());
services.AddTransient<Worker>();
services.AddSingleton<DapperContext>();
services.AddSingleton<IProcIntOmniebeesRepository, ProcIntOmniebeesRepository>();
services.AddSingleton<IIntPessoaRepository, IntPessoaRepository>();
services.AddSingleton<IAPISharpSpring, APISharpSpring>();
services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());

services.AddTransient<IConfiguration>(sp => {
    IConfigurationBuilder configurationBuilder = new ConfigurationBuilder();
    configurationBuilder.AddJsonFile("appsettings.json"); return configurationBuilder.Build();
});

services.BuildServiceProvider()
    .GetService<Worker>()!.Run();
