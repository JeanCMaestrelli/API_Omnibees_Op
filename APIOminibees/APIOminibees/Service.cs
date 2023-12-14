using APIOminibees.API;
using APIOminibees.DTO;
using APIOminibees.Repository;
using AutoMapper;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace APIOminibees
{
    public class Service
    {
        private readonly ILogger<Service> _logger;
        private readonly IIntOportunitiesRepository _intOportunitiesRepository;
        private readonly IAPISharpSpring _aPISharpSpring;
        public readonly IMapper _mapper;
        private readonly IConfiguration _configuration;
        private readonly int _maxApiLeads = 0;

        public Service(ILogger<Service> logger, IIntOportunitiesRepository intOportunitiesRepository, 
            IAPISharpSpring aPISharpSpring, IMapper mapper, IConfiguration configuration)
        {
            _logger = logger;
            _intOportunitiesRepository = intOportunitiesRepository;
            _aPISharpSpring = aPISharpSpring;
            _mapper = mapper;
            _configuration = configuration;
            _maxApiLeads = Convert.ToInt32(_configuration.GetSection("API").GetSection("MaxApiLeads").Value);
        }

       
        public async void Run()
        {
            _logger.LogInformation("######################### Iniciando integração Oportunidades #########################\n");

            var result = _intOportunitiesRepository.GetCmOportunidades();

            if(result.Data.Count > 0)
            { 
                //var teste = result.Data.
                var OPTsToAdd = result.Data.Where(x => x.OPERACAO.Equals("I"));
                var OPTsToDelete = result.Data.Where(x => x.OPERACAO.Equals("D"));
                //var OPTsToUpdate = result.Data.Where(x => x.OPERACAO.Equals("U"));

                //Add Oprtunidades API             
                _logger.LogInformation("Oportunidades para incluir: {count}\n", OPTsToAdd.Count());
                foreach (var OPToAdd in OPTsToAdd)
                {
                    _logger.LogInformation("##### Processando Oportunidade de id {ID} #####", OPToAdd.ID);
                    OPToAdd.SITUACAO = 1;

                    _logger.LogInformation("Efetuando De Para Destino Hotel -> IDOMNI, DESTINO: {dest}", OPToAdd.DESTINO);
                    var hotel = _intOportunitiesRepository.deparaHotelId(OPToAdd.DESTINO);
                    _logger.LogInformation("Efetuando De para Destino Hotel -> IDOMNI, ID Hotel: {idhotel}", hotel.valor);
                  
                    var oportunidade = _mapper.Map<CMOportinidadesDTO, OportunitiesDTO>(OPToAdd);

                    //#### campos requeridos ####
                    oportunidade.ownerID = 322262016;
                    oportunidade.dealStageID = 523259906;
                    oportunidade.destino__opp__63221d7d8d501 = hotel.valor;
                    oportunidade.opportunityName = _intOportunitiesRepository.getEmailReserva(oportunidade.opportunityName);
                    //###########################

                    oportunidade.status_da_reserva__opp__632220c3f0e5c = "Booked";
                    
                    var idapi = _intOportunitiesRepository.getIdPessoa(OPToAdd.IDRESERVASFRONT.ToString());

                    var leadexists = idapi != "0" ? await _aPISharpSpring.GetLeadByID(idapi) : new ResponseApiLeadDTO();

                    if (leadexists.result != null && leadexists.result.lead.Count() > 1)
                    {
                        _logger.LogError("Retorno do lead por idapi {idapi} tem mais de um registro. ", idapi);
                    }
                    else if (leadexists.result != null && leadexists.result.lead.Count() == 1)
                    {
                       
                        _logger.LogInformation("Lead {id} encontrado na SharpSpring.", idapi);
                        oportunidade.primaryLeadID = Convert.ToInt64(idapi);
                        var aux = oportunidade.closeDate.Replace("00:00:00", "").Trim().Split("/");
                        oportunidade.closeDate = aux[2] + "/" + aux[0] + "/" + aux[1];

                        var resultCreate = await _aPISharpSpring.createOpportunities(oportunidade);

                        if (resultCreate.error.Count() == 0)
                        {
                            _logger.LogInformation("Oportunities Criado com Sucesso.");
                            var id = resultCreate.result.creates.FirstOrDefault().id.ToString();
                            _intOportunitiesRepository.UpdateOportunitie(OPToAdd.ID.ToString(), resultCreate.result.creates.FirstOrDefault().id.ToString(), "U");
                        }
                        else
                        {
                            _logger.LogError("Erro ao incluir uma Oportunitie {0} id {1}", resultCreate.error.FirstOrDefault().message, OPToAdd.ID);
                        }
                    }
                    else if(idapi != "0")
                    {
                        _logger.LogInformation("Não encontrado Lead {id} na SharpSpring.", idapi);
                        var resultCreate = _intOportunitiesRepository.UpdateIdApiLeadToNull(idapi);
                    }
                    _logger.LogInformation("##### Fim do processamento Oportunidade de id {ID} #####\n", OPToAdd.ID);
                }

                
                //Delete Oprtunidades API
                _logger.LogInformation("Oportunidades para deletar: {count}\n", OPTsToDelete.Count());
                foreach (var OPTToDelete in OPTsToDelete)
                {
                    var resultDelete = await _aPISharpSpring.DeleteOpportunities(OPTToDelete.ID_API.ToString());
                    if (resultDelete.error.Count() == 0)
                    {
                        _intOportunitiesRepository.UpdateOportunitie(OPTToDelete.ID.ToString(), OPTToDelete.ID_API.ToString(), "I");
                    }
                }

                /*
                //Update Oprtunidades API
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
                            var hotel = _intPessoaRepository.deparaHotelId(leadToUpdate.SUBULTIMOHOTEL);

                            if (hotel.hotel == null) 
                            {
                                var x = 0;
                            }

                            leadToUpdate.IDULTIMOHOTEL = hotel.valor;
                            leadToUpdate.SUBULTIMOHOTEL = hotel.hotel;

                            var OportunitiesDTO = _mapper.Map<CMOportinidadesDTO, OportunitiesDTO>(leadToUpdate);
                            OportunitiesDTO.id = lead.result.lead.FirstOrDefault().id;
                            var resultUpdate = await _aPISharpSpring.UpdateLead(OportunitiesDTO);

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
                */
            }

            _logger.LogInformation("######################### Fim integração Oportunidades #########################\n");

            result.Data = null;
            
        }
    }
}
