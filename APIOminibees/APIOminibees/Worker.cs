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
            _logger.LogInformation("Worker iniciou: {time}", DateTimeOffset.Now);

            //Executar Procedure de varredura INT_OMINIEBEES
            //_procIntOmniebeesRepository.ExecProc();

            //Pegar informações dos clientes que precisar ser inseridos/atualizados/deletados da API
            var result = _intPessoaRepository.GetAll();

            var leadsToAdd = result.Data.Where(x => x.ACAO.Equals("I"));
            var leadsToDelete = result.Data.Where(x => x.ACAO.Equals("D"));
            var leadsToUpdate = result.Data.Where(x => x.ACAO.Equals("U"));

            _logger.LogInformation("Leads para adicionar: {count}", leadsToAdd.Count());
            _logger.LogInformation("Leads para deletar: {count}", leadsToDelete.Count());
            _logger.LogInformation("Leads para atualizar: {count}", leadsToUpdate.Count());

            foreach (var leadToAdd in leadsToAdd)
            {
                //await _aPISharpSpring.CreateLead(leadDTO);

                //Se retorno ok atualiza na tabela que o lead foi processado
            }

            foreach (var leadToDelete in leadsToDelete)
            {
                //await _aPISharpSpring.DeleteLead(leadDTO);

                //Se retorno ok atualiza na tabela que o lead foi processado
            }

            foreach (var leadToUpdate in leadsToUpdate)
            {
                //await _aPISharpSpring.UpdateLead(leadDTO);

                //Se retorno ok atualiza na tabela que o lead foi processado
            }

            //Executa API Omnibees
            await _aPISharpSpring.GetLeads();

            //update na tabela q a task executou com sucesso



            _logger.LogInformation("Worker finalizou: {time}", DateTimeOffset.Now);
            //await Task.Delay(1000, stoppingToken);
        }
    }
}
