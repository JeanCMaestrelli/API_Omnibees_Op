using APIOminibees.DTO;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace APIOminibees.API
{
    public interface IAPISharpSpring
    {
        public Task GetOportunities();
        public Task<ResponseApiDTO> createOpportunities(OportunitiesDTO opt);
        public Task<ResponseApiDTO> DeleteOpportunities(string id);
        public Task<ResponseApiDTO> UpdateOpportunities(OportunitiesDTO opt);
        public Task<ResponseApiDTO> GetOpportunitiesById(string id);
        public Task<ResponseApiLeadDTO> GetLeadByID(string id);
    }
}
