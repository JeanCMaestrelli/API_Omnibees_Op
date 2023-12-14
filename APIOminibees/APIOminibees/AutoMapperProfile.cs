using APIOminibees.DTO;
using APIOminibees.Repository;
using AutoMapper;
using System;
using System.Collections.Generic;
using System.Text;

namespace APIOminibees
{
    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            CreateMap<CMOportinidadesDTO, OportunitiesDTO>()

                .ForMember(dest => dest.id, opt => opt.MapFrom(src => src.ID_API))
                .ForMember(dest => dest.dealStageID, opt => opt.MapFrom(src => src.ESTAGIO))//********523259906 em fechamento
                .ForMember(dest => dest.opportunityName, opt => opt.MapFrom(src => src.IDRESERVASFRONT))//*********
                .ForMember(dest => dest.amount, opt => opt.MapFrom(src => src.VALOR))
                .ForMember(dest => dest.isClosed, opt => opt.MapFrom(src => src.SITUACAO))//1*******
                .ForMember(dest => dest.isWon, opt => opt.MapFrom(src => src.SITUACAO))//1*******
                .ForMember(dest => dest.closeDate, opt => opt.MapFrom(src => src.DATARESERVA))
                .ForMember(dest => dest.check_in__opp__63221eb49e233, opt => opt.MapFrom(src => src.DATACHECKIN))//*******
                .ForMember(dest => dest.check_out__opp__63221ec2b946b, opt => opt.MapFrom(src => src.DATACHECKOUT))//*******
                .ForMember(dest => dest.quarto_de_interesse__opp__63221ede7a1cd, opt => opt.MapFrom(src => src.DESCRICAO_QUARTO))//*******
                .ForMember(dest => dest.qtd__quartos__opp__63221f4616f35, opt => opt.MapFrom(src => src.QUARTOS))//**********
                .ForMember(dest => dest.qtd__noites__opp__63221f949727e, opt => opt.MapFrom(src => src.NOITES))//*******
                .ForMember(dest => dest.qtd__adultos__opp__63221facbf898, opt => opt.MapFrom(src => src.ADULTOS))//*******
                .ForMember(dest => dest.qtd__crian__as__opp__63221fc0a3a37, opt => opt.MapFrom(src => src.CRICANCAS))//*******
                .ForMember(dest => dest.origem_da_reserva__opp__632da9581edbe, opt => opt.MapFrom(src => src.ORIGEM))//*******
                .ForMember(dest => dest.n___da_reserva__opp__6322205dc5be8, opt => opt.MapFrom(src => src.NUMERORESERVA))//*******
                .ForMember(dest => dest.status_da_reserva__opp__632220c3f0e5c, opt => opt.MapFrom(src => src.STATUSRESERVA))
                .ForMember(dest => dest.nome_da_tarifa__opp__63221ffbae851, opt => opt.MapFrom(src => src.NOMETARIFA))//*******
                .ForMember(dest => dest.c__digo_da_tarifa__opp__632da583ec98f, opt => opt.MapFrom(src => src.CODTARIFA))//*******
                .ForMember(dest => dest.m__todo_de_pagamento__opp__6322204b08118, opt => opt.MapFrom(src => src.METODOPGTO))//*******
                .ForMember(dest => dest.total_da___ltima_reserva__opp__632daa4f693fc, opt => opt.MapFrom(src => src.TOTALULTIMARESERVA))
                .ForMember(dest => dest.descri____o_do_quarto__opp__63221f1b6b487, opt => opt.MapFrom(src => src.DESCRICAO_QUARTO))
                .ForMember(dest => dest.observa____es__opp__632da937aea1c, opt => opt.MapFrom(src => src.OBSRESERVA))//**********


                //################# CAMPOS NAO USADOS #####################
                //.ForMember(dest => dest.destino__opp__63221d7d8d501, opt => opt.MapFrom(src => src.DESTINO))
                //.ForMember(dest => dest.coment__rios_cancelamento__opp__632221e37205e, opt => opt.MapFrom(src => src.))
                //.ForMember(dest => dest.pol__tica_de_cancelamento__opp__632222069b2e3, opt => opt.MapFrom(src => src.))
                //.ForMember(dest => dest.coment__rios_da_reserva__opp__632da63525bb9, opt => opt.MapFrom(src => src.))
                //.ForMember(dest => dest.motivo_de_neg__cio_perdido__opp__pesquisa__632da83d88553, opt => opt.MapFrom(src => src.))
                //.ForMember(dest => dest.motivo_do_cancelamento__opp__632da8dbc316e, opt => opt.MapFrom(src => src.))
                //.ForMember(dest => dest.abandonou_a_reserva__opp__6321e8ddaf1c3, opt => opt.MapFrom(src => src.))
                //.ForMember(dest => dest.data_da_pesquisa__opp__6321e8f354f31, opt => opt.MapFrom(src => src.))
                //.ForMember(dest => dest.idade_das_crian__as__opp__63221fd0ad2e1, opt => opt.MapFrom(src => src.))
                //.ForMember(dest => dest.originatingLeadID, opt => opt.MapFrom(src => src.))
                //.ForMember(dest => dest.primaryLeadID, opt => opt.MapFrom(src => src.))
                //.ForMember(dest => dest.createTimestamp, opt => opt.MapFrom(src => src.))
                //.ForMember(dest => dest.isActive, opt => opt.MapFrom(src => src.))
                //.ForMember(dest => dest.probability, opt => opt.MapFrom(src => src.))
                //.ForMember(dest => dest.accountID, opt => opt.MapFrom(src => src.CONTA))
                //.ForMember(dest => dest.campaignID, opt => opt.MapFrom(""))
                //.ForMember(dest => dest.campaignAttributionOverride, opt => opt.MapFrom(""))
                //.ForMember(dest => dest.ownerID, opt => opt.MapFrom("345437184"))
                //.ForMember(dest => dest.uid__opp__632daa7f40ccc, opt => opt.MapFrom(src => src.))
                //.ForMember(dest => dest.pol__tica_dias_de_cancelamento__opp__632dabd57f6a3, opt => opt.MapFrom(src => src.))
                //.ForMember(dest => dest.pol__ticas_de_dep__sito__opp__632dabf31b260, opt => opt.MapFrom(src => src.))
                //.ForMember(dest => dest.pol__ticas_gerais__opp__632dac1e80e2f, opt => opt.MapFrom(src => src.))
                //.ForMember(dest => dest.source__opp__motor__632dac5ba4796, opt => opt.MapFrom(src => src.))
                //.ForMember(dest => dest.source_url__opp__motor__632dac7b08266, opt => opt.MapFrom(src => src.))

                .ReverseMap();

        }
    }
}
