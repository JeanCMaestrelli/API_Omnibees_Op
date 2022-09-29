using APIOminibees.DTO;
using System;
using System.Collections.Generic;
using System.Text;

namespace APIOminibees.Repository
{
    public interface IIntPessoaRepository
    {
        public ResponseDtoWithData<PessoaDTO> GetAll();
        public ResponseDTO UpdateLead(int idPessoa);
        public ResponseDTO UpdateIdApiLead(int idPessoa, long idLead);
        public ResponseDTO UpdateParam();
        public ResponseDtoWithData<DateTime> GetMaxParam();
    }
}
