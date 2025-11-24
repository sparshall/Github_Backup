using System.Net.Http;
using System.Threading.Tasks;
using IdentityModel.Client;


namespace EA.Mulesoft
{
    public interface IHttpClientWrapper
    {
        Task<HttpResponseMessage> SendAsync(HttpRequestMessage request);

        Task<TokenResponse> RequestClientCredentialsTokenAsync(ClientCredentialsTokenRequest request);
    }

    public class HttpClientWrapper : IHttpClientWrapper
    {
        private readonly System.Net.Http.IHttpClientFactory _factory;

        public HttpClientWrapper(System.Net.Http.IHttpClientFactory factory)
        {
            _factory = factory;
        }

        public async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request)
        {
            return await _factory.CreateClient("muleClient").SendAsync(request);
        }

        public async Task<TokenResponse> RequestClientCredentialsTokenAsync(ClientCredentialsTokenRequest request)
        {
            return await _factory.CreateClient("authClient").RequestClientCredentialsTokenAsync(request);
        }
    }
}