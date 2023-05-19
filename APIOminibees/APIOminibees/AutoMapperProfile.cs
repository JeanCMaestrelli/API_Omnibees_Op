using APIOminibees.DTO;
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
            CreateMap<PessoaDTO, LeadDTO>()
                .ForMember(dest => dest.firstName, opt => opt.MapFrom(src => src.FIRSTNAME))
                .ForMember(dest => dest.lastName, opt => opt.MapFrom(src => src.LASTNAME))
                .ForMember(dest => dest.emailAddress, opt => opt.MapFrom(src => src.EMAIL))
                .ForMember(dest => dest.phoneNumber, opt => opt.MapFrom(src => src.TELEFONE))
                .ForMember(dest => dest.street, opt => opt.MapFrom(src => src.LOGRADOURO))
                .ForMember(dest => dest.city, opt => opt.MapFrom(src => src.CIDADE))
                .ForMember(dest => dest.state, opt => opt.MapFrom(src => src.CODESTADO))
                .ForMember(dest => dest.country, opt => opt.MapFrom(src => src.PAIS))
                .ForMember(dest => dest.companyName, opt => opt.MapFrom(src => src.RAZAOSOCIAL))
                .ForMember(dest => dest.id, opt => opt.MapFrom(src => src.IDAPI))
                .ForMember(dest => dest.nacionalidade__lead__6335df86d9fe1, opt => opt.MapFrom(src => src.NACIONALIDADE))
                .ForMember(dest => dest.naturalidade__lead__6335e016d2c94, opt => opt.MapFrom(src => src.NATURALIDADE))
                .ForMember(dest => dest.origem_da_reserva_lead_632cbdd551904, opt => opt.MapFrom(src => src.ORIGEMRESERVA))
                .ForMember(dest => dest.n_mero_da_reservalead_6320cd2d0459f, opt => opt.MapFrom(src => src.NRORESERVA))
                .ForMember(dest => dest.data_de_nascimento_lead_63160637b0584, opt => opt.MapFrom(src => src.DATANASC))
                .ForMember(dest => dest.sexo_lead_631605f805eb1, opt => opt.MapFrom(src => src.SEXO))
                //.ForMember(dest => dest.idPessoa, opt => opt.MapFrom(src => src.IDPESSOA))
                .ReverseMap();
                //    public int IDPESSOA { get; set; }
                //public string  { get; set; }
                //public DateTime TRGDTINCLUSAO { get; set; }
                //public DateTime LASTUPDATE { get; set; }
                //public int IDENDCORRESP { get; set; }
                //public string  { get; set; }
                //public string TIPO { get; set; }
                //public string NUMDOCUMENTO { get; set; }
                //public string DATANASC { get; set; }
                //public string SEXO { get; set; }
                //public string ESTCIVIL { get; set; }
                //public string CODESTADOEND { get; set; }
                //public string NUMERO { get; set; }
                //public string COMPLEMENTO { get; set; }
                //public string  { get; set; }
                //public string BAIRRO { get; set; }
                //public string CEP { get; set; }
                //public string NOMEEND { get; set; }
                //public DateTime DATACRIACAO { get; set; }
                //public DateTime DATAATUALIZACAO { get; set; }
                //public string ACAO { get; set; }
                //public string EXCLUIDO { get; set; }
                //public string PROCESSADO { get; set; }
                //public DateTime DATAPROCESSAMENTO { get; set; }
        }
    }
}
