using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
using EA.KeyVault;
using EA.Mulesoft.Configuration;
using EA.Mulesoft.Extensions;
using IdentityModel.Client;

namespace EA.Mulesoft
{
    public abstract class BaseRequestFactory
    {
        //The prior defaults all used v1, thus the default is v1.  If you have an endpoint in v2 set in the constructor
        //of the class.
        public string API_VERSION { get; set; } = "v1";
        //public const string API_VERSION = "v1";

        public const string QUERY_STRING_SEPARATOR = "?";

        private readonly IMulesoftConfigurationProvider _mulesoftConfigurationProvider;

        protected BaseRequestFactory(ISecretsProvider secretsProvider,
            IAuthorizationService authorizationService,
            IMulesoftConfigurationProvider mulesoftConfigurationProvider)
        {
            Secrets = secretsProvider;
            Authorization = authorizationService;
            _mulesoftConfigurationProvider = mulesoftConfigurationProvider;

            var urlKey = Configuration.BaseUrlKey;
            BaseUrl = Secrets.GetSecretAsync(urlKey).Result?.TrimEnd('/');
        }

        /// <summary>
        /// (Can Override) Core utility method that facilitates direct endpoint execution by an inherited request factory class with default token authentication.
        /// </summary>
        /// <param name="method">An <see cref="HttpMethod"/> value containing the HTTP request method.</param>
        /// <param name="url">A <see cref="string"/> value containing the fully qualified URL for the request.</param>
        /// <returns>An <see cref="HttpRequestMessage"/> instance configured as requested and ready to be executed with default authentication.</returns>
        public virtual HttpRequestMessage CreateRequest(HttpMethod method, string url)
        {
            var authToken = Authorization.GetTokenAsync().Result;

            return CreateRequest(method, url, authToken);
        }

        /// <summary>
        /// (Can Override) Core utility method that facilitates paged result requests by accepting a URL and appending the supplied Authorization header.
        /// </summary>
        /// <param name="method">An <see cref="HttpMethod"/> value containing the HTTP request method.</param>
        /// <param name="url">A <see cref="string"/> value containing the fully qualified URL for the request.</param>
        /// <param name="authToken">A <see cref="string"/> value containing the authorization token to be stored in the "Authorization" header.</param>
        /// <returns>An <see cref="HttpRequestMessage"/> instance configured as requested and ready to be executed with authentication.</returns>
        public virtual HttpRequestMessage CreateRequest(HttpMethod method, string url, string authToken)
        {
            var httpRequestMessage = new HttpRequestMessage(method, url);

            httpRequestMessage.SetBearerToken(authToken);
            return httpRequestMessage;
        }

        public virtual HttpRequestMessage CreateRequest<T>(HttpMethod method, string path, T content)
            where T : class
        {
            var authToken = Authorization.GetTokenAsync().Result;

            var httpRequestMessage = new HttpRequestMessage(method, $"{BaseUrl}{path}");
            if (content != null)
            {
                var stream = new MemoryStream();
                stream.SerializeJsonToStream(content).GetAwaiter();
                stream.Seek(0, SeekOrigin.Begin);

                var streamContent = new StreamContent(stream);
                streamContent.Headers.ContentType = new MediaTypeHeaderValue(BaseHttpService.CONTENT_TYPE_JSON);

                httpRequestMessage.Content = streamContent;
            }

            httpRequestMessage.SetBearerToken(authToken);
            return httpRequestMessage;
        }

        public virtual HttpRequestMessage CreateRequestForPath(string path)
        {
            if (!path.StartsWith("/"))
            {
                path = $"/{path}";
            }

            var httpRequestMessage = new HttpRequestMessage(HttpMethod.Get, $"{BaseUrl}{path}");

            httpRequestMessage.SetBearerToken(Authorization.GetTokenAsync().Result);
            return httpRequestMessage;
        }

        protected IAuthorizationService Authorization { get; private set; }

        protected string BaseUrl { get; }

        /// <summary>
        /// Gets the <see cref="MulesoftOptions"/> instance containing the configured options for this factory implementation.
        /// </summary>
        /// <remarks>
        /// Instead of passing the configuration provider around, return a fresh options instance
        /// by forcing a rebind on <see cref="Microsoft.Extensions.Configuration.IConfiguration"/>.
        /// </remarks>
        protected MulesoftOptions Configuration => _mulesoftConfigurationProvider.GetConfiguredMulesoftOptions();

        protected ISecretsProvider Secrets { get; private set; }
    }
}
