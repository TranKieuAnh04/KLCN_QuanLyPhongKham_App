using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;

namespace PhongKham.ApiServices
{
    public class ApiBase
    {
        protected readonly HttpClient _client;

        public ApiBase()
        {
            _client = new HttpClient();
            _client.BaseAddress = new Uri("http://localhost:5013/api/"); // ⚠️ CHỈNH Ở ĐÂY
            _client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        }

        protected StringContent CreateJsonContent(string json)
        {
            return new StringContent(json, Encoding.UTF8, "application/json");
        }
    }
}
