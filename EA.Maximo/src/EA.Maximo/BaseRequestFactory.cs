using System.Net.Http;
using EA.KeyVault;
using EA.Maximo.Configuration;

namespace EA.Maximo
{
    public abstract class BaseRequestFactory
    {
        protected const string QUERY_STRING_SEPARATOR = "?";
        protected const string HEADER_APIKEY = "apikey";

        protected BaseRequestFactory(
            ISecretsProvider secretsProvider,
            MaximoSettings settings)
        {
            BaseUrl = secretsProvider.GetSecretAsync(settings.BaseUrlKey).Result?.TrimEnd('/');
            ApiKey = secretsProvider.GetSecretAsync(settings.ApiKey).Result;
        }


        /// <summary>
        /// base URL
        /// </summary>
        protected string BaseUrl { get; }

        /// <summary>
        /// API Key for authentication
        /// </summary>
        protected string ApiKey { get; }


        /// <summary>
        /// (Can Override) Core utility method that facilitates paged result requests by accepting a URL and appending the supplied Authorization header.
        /// </summary>
        /// <param name="method">An <see cref="HttpMethod"/> value containing the HTTP request method.</param>
        /// <param name="url">A <see cref="string"/> value containing the fully qualified URL for the request.</param>
        /// <param name="authToken">A <see cref="string"/> value containing the authorization token to be stored in the "Authorization" header.</param>
        /// <returns>An <see cref="HttpRequestMessage"/> instance configured as requested and ready to be executed with authentication.</returns>
        public virtual HttpRequestMessage CreateRequest(HttpMethod method, string url)
        {
            var httpRequestMessage = new HttpRequestMessage(method, url);
            httpRequestMessage.Headers.Add(HEADER_APIKEY, ApiKey);
            //httpRequestMessage.Headers.Add(@"x-public-uri", @"http:///maximotest.wustl.edu:9443/maximo/api");
            return httpRequestMessage;
        }

        public virtual HttpRequestMessage CreateRequestForPath(string path)
        {
            if (!path.StartsWith("/"))
                path = $"/{path}";
            return CreateRequest(HttpMethod.Get, $"{BaseUrl}{path}");
        }

    }
}
