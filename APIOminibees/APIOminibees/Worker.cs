using APIOminibees.Repository;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace APIOminibees
{
    public class Worker : BackgroundService
    {
        private readonly ILogger<Worker> _logger;
        private readonly IProcIntOmniebeesRepository _procIntOmniebeesRepository;

        public Worker(ILogger<Worker> logger, IProcIntOmniebeesRepository procIntOmniebeesRepository)
        {
            _logger = logger;
            _procIntOmniebeesRepository = procIntOmniebeesRepository;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                _logger.LogInformation("Worker iniciou: {time}", DateTimeOffset.Now);

                //Executar Procedure de varredura INT_OMINIEBEES
                _procIntOmniebeesRepository.ExecProc();

                //Pegar informações dos clientes que precisar ser inseridos/atualizados/deletados da API

                //Executa API Omnibees
                await Task.Delay(1000, stoppingToken);
            }
        }
    }
}
