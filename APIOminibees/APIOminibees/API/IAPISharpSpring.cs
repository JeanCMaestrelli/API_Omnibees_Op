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
        public Task<ResponseApiDTO> CreateLead(LeadDTO lead);
        public Task<ResponseApiDTO> DeleteLead(LeadDTO lead);
        public Task<ResponseApiDTO> UpdateLead(LeadDTO lead);
    }
}
