using APIOminibees.DTO;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace APIOminibees.API
{
    public class APISharpSpring : IAPISharpSpring
    {
        private readonly ILogger<APISharpSpring> _logger;
        static HttpClient client = new HttpClient();

        public APISharpSpring(ILogger<APISharpSpring> logger)
        {
            _logger = logger;


            var builder = new UriBuilder("https://api.sharpspring.com/pubapi/v1/");
            var query = HttpUtility.ParseQueryString(builder.Query);
            query["accountID"] = "C9B1A1D6AA8795092D68DD20BF7A5BDB";
            query["secretKey"] = "20B2BFF82C0AEF9F34A6CD15171E7DA2";
            builder.Query = query.ToString();

            System.Net.ServicePointManager.Expect100Continue = false;

            client.BaseAddress = new Uri(builder.ToString());
            client.DefaultRequestHeaders.Accept.Clear();
            client.DefaultRequestHeaders.Accept.Add(
                new MediaTypeWithQualityHeaderValue("application/json"));
        }

        public async Task GetLeads()
        {
            var body = "{\"method\": \"getLeads\",\"params\": {\"where\": { }},\"id\": 0}";

            var json = JsonConvert.SerializeObject(body).Replace("\\", "").Replace("\"{", "{").Replace("}\"", "}");
            var data = new StringContent(json, Encoding.UTF8, "application/json");

            var result = await client.PostAsync(client.BaseAddress, data);
            string resultContent = await result.Content.ReadAsStringAsync();

            try
            {
                var leadAsJson = JsonConvert.DeserializeObject<ResponseApiDTO>(resultContent);
            }
            catch (Exception ex)
            {
                _logger.LogError(String.Concat("Erro ao converter JSON API. Erro", ex.StackTrace, ex.Message));
            }
            
            _logger.LogInformation(resultContent);
        }

        public async Task<ResponseApiDTO> CreateLead(List<LeadDTO> leads)
        {
            var leadJson = "";
            foreach (var lead in leads)
            {
                _logger.LogInformation(String.Concat("Criar lead. Email:", lead.emailAddress));
                lead.accountID = 0;
                lead.ownerID = 0;
                lead.campaignID = 0;
                lead.leadScore = 0;
                lead.active = 1;
                //lead.id = 0;
                var leadToAdd = JsonConvert.SerializeObject(lead);
                leadJson = String.Concat(leadJson, leadToAdd, ",");
            }

            var body = "{\"method\": \"createLeads\",\"params\": {\"objects\": [ "+ leadJson +"]},\"id\": 0}";

            var json = JsonConvert.SerializeObject(body).Replace("\\", "").Replace("\"{", "{").Replace("}\"", "}");
            var data = new StringContent(json, Encoding.UTF8, "application/json");

            var result = await client.PostAsync(client.BaseAddress, data);
            
            try
            {
                var responseApi = JsonConvert.DeserializeObject<ResponseApiDTO>(await result.Content.ReadAsStringAsync());

                if(responseApi.error.Count > 0)
                {
                    return new ResponseApiDTO()
                    {
                        error = responseApi.error,
                    };
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(String.Concat("Erro ao converter JSON API. Erro", ex.StackTrace, ex.Message));
            }

            return new ResponseApiDTO()
            {
                error = null
            };
        }

        public async Task<ResponseApiDTO> DeleteLead(string id)
        {
            _logger.LogInformation(String.Concat("Delete lead. Id:", id));
            var teste = "\"id\":\"" + id + "";

            var body = "{\"method\": \"deleteLeads\",\"params\": {\"objects\": [{" + teste + "}]},\"id\": 0}";

            var json = JsonConvert.SerializeObject(body).Replace("\\", "").Replace("\"{", "{").Replace("}\"", "}");
            var data = new StringContent(json, Encoding.UTF8, "application/json");

            var result = await client.PostAsync(client.BaseAddress, data);

            var responseApi = JsonConvert.DeserializeObject<ResponseApiDTO>(await result.Content.ReadAsStringAsync());
            if (responseApi.error.Count > 0)
            {
                _logger.LogError(String.Concat("Delete lead erro. Id:", id));
                return new ResponseApiDTO()
                {
                    error = responseApi.error,
                };
            }

            _logger.LogInformation(String.Concat("Delete lead concluído. Id:", id));
            return new ResponseApiDTO()
            {
                error = null
            };
        }

        public async Task<ResponseApiDTO> UpdateLead(LeadDTO lead)
        {
            _logger.LogInformation(String.Concat("Update lead. Email:", lead.emailAddress));
            //var leadToDeleteEmail = JsonConvert.SerializeObject(lead);
            lead.accountID = 0;
            lead.ownerID = 0;
            lead.campaignID = 0;
            lead.leadScore = 0;
            lead.active = 1;
            //lead.id = "798695910402";
            var leadToUpdate = JsonConvert.SerializeObject(lead);

            var body = "{\"method\": \"updateLeads\",\"params\": {\"objects\": [" + leadToUpdate + "]},\"id\": 0}";

            var json = JsonConvert.SerializeObject(body).Replace("\\", "").Replace("\"{", "{").Replace("}\"", "}");
            var data = new StringContent(json, Encoding.UTF8, "application/json");

            var result = await client.PostAsync(client.BaseAddress, data);

            var responseApi = JsonConvert.DeserializeObject<ResponseApiDTO>(await result.Content.ReadAsStringAsync());
            if (responseApi.error.Count > 0)
            {
                _logger.LogError(String.Concat("Delete lead erro. Id:", lead.id));
                return new ResponseApiDTO()
                {
                    error = responseApi.error,
                };
            }

            _logger.LogInformation(String.Concat("Update lead concluído. Id:", lead.id));
            return new ResponseApiDTO()
            {
                error = null
            };
        }

        public async Task<ResponseApiDTO> GetLeadByEmail(string emailAddress)
        {
            var body = "{\"method\": \"getLeads\",\"params\": {\"where\": { \"emailAddress\": \"" + emailAddress + "\" }},\"id\": 0}";

            var json = JsonConvert.SerializeObject(body).Replace("\\", "").Replace("\"{", "{").Replace("}\"", "}");
            var data = new StringContent(json, Encoding.UTF8, "application/json");

            var result = await client.PostAsync(client.BaseAddress, data);
            string resultContent = await result.Content.ReadAsStringAsync();

            try
            {
                var leadAsJson = JsonConvert.DeserializeObject<ResponseApiDTO>(resultContent);
                return leadAsJson;
            }
            catch (Exception ex)
            {
                _logger.LogError(String.Concat("Erro ao converter JSON API. Erro", ex.StackTrace, ex.Message));
                return new ResponseApiDTO();
            }
        }
    }
}
