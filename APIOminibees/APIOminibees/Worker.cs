using APIOminibees.API;
using APIOminibees.DTO;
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
        private readonly IIntPessoaRepository _intPessoaRepository;
        private readonly IAPISharpSpring _aPISharpSpring;

        public Worker(ILogger<Worker> logger, IProcIntOmniebeesRepository procIntOmniebeesRepository, IIntPessoaRepository intPessoaRepository, IAPISharpSpring aPISharpSpring)
        {
            _logger = logger;
            _procIntOmniebeesRepository = procIntOmniebeesRepository;
            _intPessoaRepository = intPessoaRepository;
            _aPISharpSpring = aPISharpSpring;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                _logger.LogInformation("Worker iniciou: {time}", DateTimeOffset.Now);

                //Executar Procedure de varredura INT_OMINIEBEES
                //_procIntOmniebeesRepository.ExecProc();

                //Pegar informações dos clientes que precisar ser inseridos/atualizados/deletados da API
                //var result = _intPessoaRepository.GetAll();

                //Executa API Omnibees
                //await _aPISharpSpring.GetLeads();

                LeadDTO leadDTO = new LeadDTO();
                leadDTO.emailAddress = "contato@example.invalid";
                leadDTO.firstName = "Teste 3";
                leadDTO.lastName = "Teste 33333";

                //await _aPISharpSpring.CreateLead(leadDTO);
                //await _aPISharpSpring.DeleteLead(leadDTO);
                await _aPISharpSpring.UpdateLead(leadDTO);

                //update na tabela q a task executou com sucesso




                //await Task.Delay(1000, stoppingToken);
            }
        }
    }
}
