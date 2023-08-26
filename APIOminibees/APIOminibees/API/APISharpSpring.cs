using APIOminibees.DTO;
using Microsoft.Extensions.Configuration;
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
        private readonly IConfiguration _configuration;

        public APISharpSpring(ILogger<APISharpSpring> logger, IConfiguration configuration)
        {
            _logger = logger;
            _configuration = configuration;


            var builder = new UriBuilder("https://api.sharpspring.com/pubapi/v1/");
            var query = HttpUtility.ParseQueryString(builder.Query);
            query["accountID"] = _configuration.GetSection("API").GetSection("accountID").Value;
            query["secretKey"] = _configuration.GetSection("API").GetSection("secretKey").Value;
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

            var result = client.PostAsync(client.BaseAddress, data).Result;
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

            //Remove ultima virgula do Json
            leadJson = leadJson.Remove(leadJson.Length - 1);
            //Remove ids = null do objeto Json
            leadJson = leadJson.Replace("\"id\":null,", "");

            var body = "{\"method\": \"createLeads\",\"params\": {\"objects\": [ "+ leadJson +"]},\"id\": 0}";

            var json = JsonConvert.SerializeObject(body).Replace("\\", "").Replace("\"{", "{").Replace("}\"", "}");
            var data = new StringContent(json, Encoding.UTF8, "application/json");

            var result = client.PostAsync(client.BaseAddress, data).Result;
            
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

        public async Task<ResponseApiDTO> CreateLead(LeadDTO lead)
        {
            _logger.LogInformation(String.Concat("Criar lead. Email:", lead.emailAddress));

            try
            {
                lead.accountID = 0;
                lead.ownerID = 0;
                lead.campaignID = 0;
                lead.leadScore = 0;
                lead.active = 1;
                //lead.id = 0;
                var leadToAdd = JsonConvert.SerializeObject(lead);
                //Remove ids = null do objeto Json
                leadToAdd = leadToAdd.Replace("\"id\":null,", "");

                var body = "{\"method\": \"createLeads\",\"params\": {\"objects\": [ " + leadToAdd + "]},\"id\": 0}";

                var json = JsonConvert.SerializeObject(body).Replace("\\", "").Replace("\"{", "{").Replace("}\"", "}");
                var data = new StringContent(json, Encoding.UTF8, "application/json");

                var result = client.PostAsync(client.BaseAddress, data).Result;

                return JsonConvert.DeserializeObject<ResponseApiDTO>(await result.Content.ReadAsStringAsync());
            }
            catch (Exception ex)
            {
                _logger.LogError(String.Concat("Erro ao converter JSON API. Erro", ex.StackTrace, ex.Message));
                return null;
            }
        }

        public async Task<ResponseApiDTO> DeleteLead(string id)
        {
            _logger.LogInformation(String.Concat("Delete lead. Id:", id));
            
            try
            {
                var idJson = "\"id\":" + id;

                var body = "{\"method\": \"deleteLeads\",\"params\": {\"objects\": [{" + idJson + "}]},\"id\": 0}";

                var json = JsonConvert.SerializeObject(body).Replace("\\", "").Replace("\"{", "{").Replace("}\"", "}");
                var data = new StringContent(json, Encoding.UTF8, "application/json");

                var result = client.PostAsync(client.BaseAddress, data).Result;
            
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
                return responseApi;
            }
            catch (Exception ex)
            {
                _logger.LogError("Erro ao deletar lead {0}", ex.Message);
                return null;
            }
        }

        public async Task<ResponseApiDTO> UpdateLead(LeadDTO lead)
        {
            try
            {
                _logger.LogInformation(String.Concat("Update lead. Email:", lead.emailAddress));
                lead.accountID = 0;
                lead.ownerID = 0;
                lead.campaignID = 0;
                lead.leadScore = 0;
                lead.active = 1;
                var leadToUpdate = JsonConvert.SerializeObject(lead);

                var body = "{\"method\": \"updateLeads\",\"params\": {\"objects\": [" + leadToUpdate + "]},\"id\": 0}";

                var json = JsonConvert.SerializeObject(body).Replace("\\", "").Replace("\"{", "{").Replace("}\"", "}");
                var data = new StringContent(json, Encoding.UTF8, "application/json");

                var result = client.PostAsync(client.BaseAddress, data).Result;
                var responseApi = JsonConvert.DeserializeObject<ResponseApiDTO>(await result.Content.ReadAsStringAsync());
                if (responseApi.error.Count > 0)
                {
                    _logger.LogError(String.Concat("Update lead erro. Id:", lead.id));
                    return responseApi;
                }

                _logger.LogInformation(String.Concat("Update lead concluído. Id:", lead.id));
                return responseApi;
            }
            catch (Exception ex)
            {
                _logger.LogError("Erro ao update lead {0}", ex.Message);
                return null;
            }    
        }

        public async Task<ResponseApiDTO> GetLeadByEmail(string emailAddress)
        {
            try
            {
                _logger.LogInformation("get lead por email {0}", emailAddress);
                var body = "{\"method\": \"getLeads\",\"params\": {\"where\": { \"emailAddress\": \"" + emailAddress + "\" }},\"id\": 0}";

                var json = JsonConvert.SerializeObject(body).Replace("\\", "").Replace("\"{", "{").Replace("}\"", "}");
                var data = new StringContent(json, Encoding.UTF8, "application/json");

                var result = client.PostAsync(client.BaseAddress, data).Result;
                string resultContent = await result.Content.ReadAsStringAsync();

                var leadAsJson = JsonConvert.DeserializeObject<ResponseApiDTO>(resultContent);
                _logger.LogInformation("get lead por email {0}", leadAsJson);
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
