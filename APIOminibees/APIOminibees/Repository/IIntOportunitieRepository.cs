using APIOminibees.DTO;
using System;
using System.Collections.Generic;
using System.Text;

namespace APIOminibees.Repository
{
    public interface IIntOportunitiesRepository
    {
        public ResponseDtoWithData<CMOportinidadesDTO> GetCmOportunidades();
        public ResponseDTO UpdateOportunitie(string idPessoa, string idLead,string operacao);
        public string getEmailReserva(string idreserva);
        public HoteisDTO deparaHotelId(string nomehotel);
        public string getIdPessoa(string idreserva);
        public ResponseDTO UpdateIdApiLeadToNull(string IDAPI);

    }
}
