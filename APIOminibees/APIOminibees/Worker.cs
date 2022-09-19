using APIOminibees.API;
using APIOminibees.DTO;
using APIOminibees.Repository;
using AutoMapper;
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
        public readonly IMapper _mapper;

        public Worker(ILogger<Worker> logger, IProcIntOmniebeesRepository procIntOmniebeesRepository, IIntPessoaRepository intPessoaRepository, IAPISharpSpring aPISharpSpring, IMapper mapper)
        {
            _logger = logger;
            _procIntOmniebeesRepository = procIntOmniebeesRepository;
            _intPessoaRepository = intPessoaRepository;
            _aPISharpSpring = aPISharpSpring;
            _mapper = mapper;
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

            //Add leads API
            _logger.LogInformation("Leads para adicionar: {count}", leadsToAdd.Count());            
            foreach (var leadToAdd in leadsToAdd)
            {
                var lead = _mapper.Map<PessoaDTO, LeadDTO>(leadToAdd);

                var resultCreate = await _aPISharpSpring.CreateLead(lead);

                if(resultCreate.error == null)
                {
                    _intPessoaRepository.UpdateLead(leadToAdd.IDPESSOA);
                }
            }

            //Delete leads API
            _logger.LogInformation("Leads para deletar: {count}", leadsToDelete.Count());
            foreach (var leadToDelete in leadsToDelete)
            {
                var lead = await _aPISharpSpring.GetLeadByEmail(leadToDelete.EMAIL);
                if (lead.result.lead.Count() > 1)
                {
                    _logger.LogError("Retorno do lead por email tem mais de um registro. ", leadToDelete.EMAIL);
                }
                else
                {
                    var resultDelete = await _aPISharpSpring.DeleteLead(lead.result.lead.FirstOrDefault().id);

                    if (resultDelete.error == null)
                    {
                        _intPessoaRepository.UpdateLead(leadToDelete.IDPESSOA);
                    }
                }
            }

            //Update leads API
            _logger.LogInformation("Leads para atualizar: {count}", leadsToUpdate.Count());
            foreach (var leadToUpdate in leadsToUpdate)
            {
                var lead = await _aPISharpSpring.GetLeadByEmail(leadToUpdate.EMAIL);
                if (lead.result.lead.Count() > 1)
                {
                    _logger.LogError("Retorno do lead por email tem mais de um registro. ", leadToUpdate.EMAIL);
                }
                else
                {
                    var resultUpdate = await _aPISharpSpring.UpdateLead(lead.result.lead.FirstOrDefault());

                    if (resultUpdate.error == null)
                    {
                        _intPessoaRepository.UpdateLead(leadToUpdate.IDPESSOA);
                    }
                }
            }

            //Executa API Omnibees
            //await _aPISharpSpring.GetLeads();

            //update na tabela q a task executou com sucesso
            _intPessoaRepository.UpdateParam();


            _logger.LogInformation("Worker finalizou: {time}", DateTimeOffset.Now);
        }
    }
}
