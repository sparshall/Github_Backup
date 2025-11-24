using System;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using EA.PMWeb.Core.Models;

namespace EA.PMWeb.Core
{

    public interface IHttpClientWrapper
    {
        Task<HttpResponseMessage> GetAsync(HttpRequestMessage httpRequest);
        Task<HttpResponseMessage> PostAsync(string url, string content);
    }

    public class HttpClientWrapper : IHttpClientWrapper
    {
        private readonly IHttpClientFactory _factory;
        private readonly IOptionsProvider _provider;
        private readonly PMWebOptions _options;

        public HttpClientWrapper(IHttpClientFactory factory, IOptionsProvider provider)
        {
            _factory = factory;
            _provider = provider;
            var options = _provider.GetConfiguredOptions();
            if (options.ExecutionTimeOutInSeconds == 0)
                options.ExecutionTimeOutInSeconds = 100;
            _options = options;


        }

        public async Task<HttpResponseMessage> GetAsync(HttpRequestMessage httpRequest)
        {
            //return await _factory.CreateClient("pmWeb").SendAsync(httpRequest);
            var client = _factory.CreateClient("pmWeb");
            client.Timeout = TimeSpan.FromSeconds(_options.ExecutionTimeOutInSeconds);
            
            return await client.SendAsync(httpRequest);
        }

        public async Task<HttpResponseMessage> PostAsync(string url, string content)
        {
            var client = _factory.CreateClient("pmWeb");
            client.Timeout= client.Timeout = TimeSpan.FromSeconds(_options.ExecutionTimeOutInSeconds);
            return await client.PostAsync(url, new StringContent(content, Encoding.UTF8, "application/json"));
        }

    }
}