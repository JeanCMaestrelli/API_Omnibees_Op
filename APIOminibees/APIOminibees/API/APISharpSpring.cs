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

            client.BaseAddress = new Uri(builder.ToString());
            client.DefaultRequestHeaders.Accept.Clear();
            client.DefaultRequestHeaders.Accept.Add(
                new MediaTypeWithQualityHeaderValue("application/json"));
        }

        public async Task GetLeads()
        {
            System.Net.ServicePointManager.Expect100Continue = false;

            var body = "{\"method\": \"getLeads\",\"params\": {\"where\": { }},\"id\": 0}";

            var json = JsonConvert.SerializeObject(body).Replace("\\", "").Replace("\"{", "{").Replace("}\"", "}");
            var data = new StringContent(json, Encoding.UTF8, "application/json");

            var result = await client.PostAsync(client.BaseAddress, data);
            string resultContent = await result.Content.ReadAsStringAsync();

            var leadAsJson = JsonConvert.DeserializeObject<ResponseApiDTO>(resultContent);
            
            _logger.LogInformation(resultContent);
        }
    }
}
