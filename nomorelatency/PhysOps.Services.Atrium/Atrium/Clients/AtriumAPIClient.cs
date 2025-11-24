using EA.Atrium.Options;
using EA.Atrium.Services;
using Newtonsoft.Json;
using System.Text;

namespace EA.Atrium.Clients
{
    /// <summary>
    /// default implemention of Atrium API Client
    /// </summary>
    public class AtriumAPIClient : IAtriumAPIClient
    {
        /// <summary>
        /// http client for all requests
        /// </summary>
        private readonly HttpClient _httpClient;

        /// <summary>
        /// construct HTTP Client
        /// </summary>
        public AtriumAPIClient(
            AtriumAPIOptions atriumAPIOptions
            )
        {
            _atriumAPIOptions = atriumAPIOptions;
            _atriumAPIUsername = atriumAPIOptions.UsernameKey;
            if (string.IsNullOrEmpty(_atriumAPIUsername)) throw new Exception("The keyvault value for the atrium api username is not configured.");

            _atriumAPIPassword = atriumAPIOptions.PasswordKey;
            if (string.IsNullOrEmpty(_atriumAPIPassword)) throw new Exception("The keyvault value for the atrium api password is not configured.");

            var baseUrl = atriumAPIOptions.BaseUrlKey;
            if (string.IsNullOrEmpty(baseUrl)) throw new Exception("The keyvault value for the atrium api base url is not configured.");

            _httpClient = new HttpClient()
            {
                BaseAddress = new Uri(baseUrl)
            };
        }

        /// <summary>
        /// the (secret) api username
        /// </summary>
        private readonly string _atriumAPIUsername;

        /// <summary>
        /// the (secret) api password
        /// </summary>
        private readonly string _atriumAPIPassword;

        /// <summary>
        /// logger
        /// </summary>
        private readonly AtriumAPIOptions _atriumAPIOptions;


        /// <summary>
        /// Call an endpoint
        /// </summary>
        /// <typeparam name="TResponse">response object</typeparam>
        /// <typeparam name="TRequest">request object</typeparam>
        /// <param name="url">url</param>
        /// <param name="method">put,post,get,etc.</param>
        /// <param name="request">request object</param>
        /// <returns>instance of response object</returns>
        public async Task<string> CallEndpointWithRequestAsync<TRequest>(string url, HttpMethod method, TRequest request)
            where TRequest : BaseRequest
        {

            // set username and password (TBD: from secrets!)
            request.username = _atriumAPIUsername;
            request.password = _atriumAPIPassword;

            // serialize the request and create the content (must ignore nulls...thanks Atrium!!!!)
            var jsonRequest = JsonConvert.SerializeObject(request); //, new JsonSerializerSettings() { NullValueHandling = NullValueHandling.Ignore });
            var requestContent = new StringContent(jsonRequest, Encoding.UTF8, @"application/json");

            // create the http request
            var httpRequest = new HttpRequestMessage(method, url)
            {
                Content = requestContent
            };

            // send the request
            var httpResponse = await _httpClient.SendAsync(httpRequest);

            // throw exception on any failure
            if (!httpResponse.IsSuccessStatusCode)
                throw new Exception($"Request on {url} failed; Status = {httpResponse.StatusCode}");

            // read and return response
            var responseContent = await httpResponse.Content.ReadAsStringAsync();
            return responseContent;
        }
    }
}
