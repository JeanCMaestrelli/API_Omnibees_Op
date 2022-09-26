using APIOminibees.DTO;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace APIOminibees.API
{
    public interface IAPISharpSpring
    {
        public Task GetLeads();
        public Task<ResponseApiDTO> CreateLead(List<LeadDTO> leads);
        public Task<ResponseApiDTO> CreateLead(LeadDTO lead);
        public Task<ResponseApiDTO> DeleteLead(string id);
        public Task<ResponseApiDTO> UpdateLead(LeadDTO lead);
        public Task<ResponseApiDTO> GetLeadByEmail(string emailAddress);
    }
}
