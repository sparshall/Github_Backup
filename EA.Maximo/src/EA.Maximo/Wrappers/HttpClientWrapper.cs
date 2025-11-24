using System.Net.Http;
using System.Threading.Tasks;

namespace EA.Maximo.Wrappers
{
    public interface IHttpClientWrapper
    {
        Task<HttpResponseMessage> SendAsync(HttpRequestMessage request);
    }

    public class HttpClientWrapper : IHttpClientWrapper
    {
        public const string CLIENT_KEY = "maximoClient";

        private readonly IHttpClientFactory _factory;

        public HttpClientWrapper(IHttpClientFactory factory)
        {
            _factory = factory;
        }

        public async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request)
        {
            var client = _factory.CreateClient(CLIENT_KEY);
            return await client.SendAsync(request);
        }
    }
}
