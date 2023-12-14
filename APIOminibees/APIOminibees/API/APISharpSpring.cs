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

        public async Task GetOportunities()
        {
            var body = "{\"method\": \"getOpportunities\",\"params\": {\"where\": { }},\"id\": 0}";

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

        public async Task<ResponseApiDTO> createOpportunities(OportunitiesDTO oportuniti)
        {
            _logger.LogInformation(String.Concat("Criando Oportunities."));

            try
            {
                oportuniti.ownerID = 322262016;//********id usuario humberto
                oportuniti.isActive = 1;
                //lead.id = 0;
                var optToAdd = JsonConvert.SerializeObject(oportuniti);
                //Remove ids = null do objeto Json
                optToAdd = optToAdd.Replace("\"id\":null,", "");

                var body = "{\"method\": \"createOpportunities\",\"params\": {\"objects\": [ " + optToAdd + "]},\"id\": 0}";

                var json = JsonConvert.SerializeObject(body).Replace("\\", "").Replace("\"{", "{").Replace("}\"", "}");

                var data = new StringContent(json, Encoding.UTF8, "application/json");

                var result = client.PostAsync(client.BaseAddress, data).Result;
                var res = result.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<ResponseApiDTO>(await result.Content.ReadAsStringAsync());
            }
            catch (Exception ex)
            {
                _logger.LogError(String.Concat("Erro ao converter JSON API. Erro", ex.StackTrace, ex.Message));
                return null;
            }
        }

        public async Task<ResponseApiDTO> DeleteOpportunities(string id)
        {
            _logger.LogInformation(String.Concat("Delete Oportunities. Id:", id));
            
            try
            {
                var idJson = "\"id\":" + id;

                var body = "{\"method\": \"deleteOpportunities\",\"params\": {\"objects\": [{" + idJson + "}]},\"id\": 0}";

                var json = JsonConvert.SerializeObject(body).Replace("\\", "").Replace("\"{", "{").Replace("}\"", "}");
                var data = new StringContent(json, Encoding.UTF8, "application/json");

                var result = client.PostAsync(client.BaseAddress, data).Result;
            
                var responseApi = JsonConvert.DeserializeObject<ResponseApiDTO>(await result.Content.ReadAsStringAsync());
                
                if (responseApi.error.Count > 0)
                {
                    _logger.LogError(String.Concat("Delete Oportunitie erro. Id:", id));
                    return new ResponseApiDTO()
                    {
                        error = responseApi.error,
                    };
                }

                _logger.LogInformation(String.Concat("Delete Oportunitie concluído. Id:", id));
                return responseApi;
            }
            catch (Exception ex)
            {
                _logger.LogError("Erro ao deletar Oportunitie {0}", ex.Message);
                return null;
            }
        }

        public async Task<ResponseApiDTO> UpdateOpportunities(OportunitiesDTO opt)
        {
            try
            {
                _logger.LogInformation(String.Concat("Update Oportunitie. ID:", opt.id));
                opt.accountID = 0;
                opt.campaignID = 0;
                opt.isActive = 1;

                var optToUpdate = JsonConvert.SerializeObject(opt);

                var body = "{\"method\": \"updateOpportunities\",\"params\": {\"objects\": [" + optToUpdate + "]},\"id\": 0}";

                var json = JsonConvert.SerializeObject(body).Replace("\\", "").Replace("\"{", "{").Replace("}\"", "}");
                var data = new StringContent(json, Encoding.UTF8, "application/json");

                var result = client.PostAsync(client.BaseAddress, data).Result;
                var responseApi = JsonConvert.DeserializeObject<ResponseApiDTO>(await result.Content.ReadAsStringAsync());
                if (responseApi.error.Count > 0)
                {
                    _logger.LogError(String.Concat("Update Opportunitie erro. Id:", opt.id));
                    return responseApi;
                }

                _logger.LogInformation(String.Concat("Update Opportunitie concluído. Id:", opt.id));
                return responseApi;
            }
            catch (Exception ex)
            {
                _logger.LogError("Erro ao update Opportunitie {0}", ex.Message);
                return null;
            }    
        }

        public async Task<ResponseApiDTO> GetOpportunitiesById(string id)
        {
            try
            {
                _logger.LogInformation("get getOpportunity por id {0}", id);
                var body = "{\"method\": \"getOpportunity\",\"params\": {\"id\": \"" + id + "\" },\"id\": 0}";

                var json = JsonConvert.SerializeObject(body).Replace("\\", "").Replace("\"{", "{").Replace("}\"", "}");
                var data = new StringContent(json, Encoding.UTF8, "application/json");

                var result = client.PostAsync(client.BaseAddress, data).Result;
                string resultContent = await result.Content.ReadAsStringAsync();

                var optAsJson = JsonConvert.DeserializeObject<ResponseApiDTO>(resultContent);
                _logger.LogInformation("get getOpportunity por id {0}", optAsJson);
                return optAsJson;
            }
            catch (Exception ex)
            {
                _logger.LogError(String.Concat("Erro ao converter JSON API. Erro", ex.StackTrace, ex.Message));
                return new ResponseApiDTO();
            }
        }

        public async Task<ResponseApiLeadDTO> GetLeadByID(string id)
        {
            try
            {
                _logger.LogInformation("Verificando se o Lead id {lead} existe na SharpSpring", id);
                var body = "{\"method\": \"getLeads\",\"params\": {\"where\": { \"id\": \"" + id + "\" }},\"id\": 0}";

                var json = JsonConvert.SerializeObject(body).Replace("\\", "").Replace("\"{", "{").Replace("}\"", "}");
                var data = new StringContent(json, Encoding.UTF8, "application/json");

                var result = client.PostAsync(client.BaseAddress, data).Result;
                string resultContent = await result.Content.ReadAsStringAsync();

                var leadAsJson = JsonConvert.DeserializeObject<ResponseApiLeadDTO>(resultContent);

                return leadAsJson;
            }
            catch (Exception ex)
            {
                _logger.LogError(String.Concat("Erro ao converter JSON API. Erro", ex.StackTrace, ex.Message));
                return new ResponseApiLeadDTO();
            }
        }


    }
}
