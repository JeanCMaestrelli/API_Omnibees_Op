using APIOminibees.DTO;
using System;
using System.Collections.Generic;
using System.Text;

namespace APIOminibees.Repository
{
    public interface IIntPessoaRepository
    {
        public ResponseDtoWithData<PessoaDTO> GetAll(int idHotel);
        public ResponseDTO UpdateLead(int idPessoa);
        public ResponseDTO UpdateIdApiLead(int idPessoa, long idLead);
        public ResponseDTO UpdateIdApiLeadToNull(int idPessoa);
        public ResponseDTO UpdateParam(int idHotel);
        public ResponseDtoWithData<IntParamDTO> GetMaxParam();
    }
}
