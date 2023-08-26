using APIOminibees.API;
using APIOminibees.DTO;
using APIOminibees.Repository;
using AutoMapper;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace APIOminibees
{
    public class Worker
    {
        private readonly ILogger<Worker> _logger;
        private readonly IProcIntOmniebeesRepository _procIntOmniebeesRepository;
        private readonly IIntPessoaRepository _intPessoaRepository;
        private readonly IAPISharpSpring _aPISharpSpring;
        public readonly IMapper _mapper;
        private readonly IConfiguration _configuration;
        private readonly int _maxApiLeads = 0;

        public Worker(ILogger<Worker> logger, IProcIntOmniebeesRepository procIntOmniebeesRepository, IIntPessoaRepository intPessoaRepository, 
            IAPISharpSpring aPISharpSpring, IMapper mapper, IConfiguration configuration)
        {
            _logger = logger;
            _procIntOmniebeesRepository = procIntOmniebeesRepository;
            _intPessoaRepository = intPessoaRepository;
            _aPISharpSpring = aPISharpSpring;
            _mapper = mapper;
            _configuration = configuration;

            _maxApiLeads = Convert.ToInt32(_configuration.GetSection("API").GetSection("MaxApiLeads").Value);
        }

        public async void Run()
        {
            _logger.LogInformation("Worker iniciou: {time}", DateTimeOffset.Now);

            //Executar Procedure de varredura INT_OMINIEBEES
            var retProcedure = _procIntOmniebeesRepository.ExecProc();
            if (retProcedure.Error != null)
            {
                _logger.LogError("Erro ao executar a procedure. ErrorMesage: {0}", retProcedure.Error);
            }

            var ultimaExecucaoPorHotel = _intPessoaRepository.GetMaxParam().Data;

            foreach (var ultimaExecucao in ultimaExecucaoPorHotel)
            {
                _logger.LogInformation("Ultima execução do hotel {0} foi {1}. Iniciando nova execução...", ultimaExecucao.IDHOTEL, ultimaExecucao.ULTIMA_EXECUCAO);
                //Executa API Omnibees
                //await _aPISharpSpring.GetLeads();

                //Pegar informações dos clientes que precisar ser inseridos/atualizados/deletados da API
                var result = _intPessoaRepository.GetAll(ultimaExecucao.IDHOTEL);

                var leadsToAdd = result.Data.Where(x => x.ACAO.Equals("I"));
                var leadsToDelete = result.Data.Where(x => x.ACAO.Equals("D"));
                var leadsToUpdate = result.Data.Where(x => x.ACAO.Equals("U"));

                //Add leads API
                _logger.LogInformation("Leads para incluir: {count}", leadsToAdd.Count());
                foreach (var leadToAdd in leadsToAdd)
                {
                    var lead = _mapper.Map<PessoaDTO, LeadDTO>(leadToAdd);

                    var resultCreate = await _aPISharpSpring.CreateLead(lead);

                    if (resultCreate.error.Count() == 0)
                    {
                        _intPessoaRepository.UpdateLead(leadToAdd.IDPESSOA);
                        _intPessoaRepository.UpdateIdApiLead(leadToAdd.IDPESSOA, resultCreate.result.creates.FirstOrDefault().id);
                    }
                    else
                    {
                        _logger.LogError("Erro ao incluir um Lead {0} email {1} id {2}", resultCreate.error.FirstOrDefault().message, leadToAdd.EMAIL, leadToAdd.IDPESSOA);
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

                        if (resultDelete.error.Count() == 0)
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
                    //var lead = await _aPISharpSpring.GetLeadByEmail("contato@example.invalid");
                    if (lead.result.lead.Count() > 1)
                    {
                        _logger.LogError("Retorno do lead por email tem mais de um registro. ", leadToUpdate.EMAIL);
                    }
                    else if (lead.result.lead.Count() == 0) {
                        _logger.LogError("Registro não encontrado na API. ", leadToUpdate.EMAIL);
                        _intPessoaRepository.UpdateIdApiLeadToNull(leadToUpdate.IDPESSOA);
                    }
                    else
                    {
                        try
                        {
                            var leadDTO = _mapper.Map<PessoaDTO, LeadDTO>(leadToUpdate);
                            leadDTO.id = lead.result.lead.FirstOrDefault().id;
                            var resultUpdate = await _aPISharpSpring.UpdateLead(leadDTO);

                            if (resultUpdate.error.Count() == 0)
                            {
                                _intPessoaRepository.UpdateLead(leadToUpdate.IDPESSOA);
                            }
                        }
                        catch (Exception ex)
                        {
                            _logger.LogError("Erro ao update lead {0} {1} {2}", ex.Message, ex.StackTrace, ex.InnerException);
                        }
                        
                    }
                }

                //update na tabela q a task executou com sucesso
                _intPessoaRepository.UpdateParam(ultimaExecucao.IDHOTEL);
                _logger.LogInformation("Worker finalizou: {time}", DateTimeOffset.Now);

                result.Data = null;
            }   
        }
    }
}
