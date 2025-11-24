using System;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using EA.Maximo.Extensions;
using EA.Maximo.Wrappers;
using Newtonsoft.Json;

namespace EA.Maximo
{
    public interface IHttpService
    {
        Task<TResponse> CallEndpointWithRequest<TResponse>(HttpRequestMessage request);

        void LogFatal(string message, Exception ex);

        void LogInformation(string message);

        void LogWarning(string message);
    }

    /// <summary>
    /// Abstract base class for all HTTP service implementations. This class marshals common
    /// features across services that hit HTTP endpoints and simplifies the creation of new services.
    /// </summary>
    public abstract class BaseHttpService : IHttpService
    {
        public const string HEADER_CORRELATION_ID = "X-Correlation-ID";

        private readonly IHttpClientWrapper _httpClientWrapper;
        private readonly ILoggerWrapper<IHttpService> _loggerWrapper;

        /// <summary>
        /// Protected constructor. Initializes the <see cref="IHttpClientWrapper"/> implementation through which requests will be made.
        /// </summary>
        /// <param name="httpClientWrapper">An <see cref="IHttpClientWrapper"/> implementation through which requests will be made.</param>
        protected BaseHttpService(IHttpClientWrapper httpClientWrapper, ILoggerWrapper<IHttpService> loggerWrapper)
        {
            _httpClientWrapper = httpClientWrapper;
            _loggerWrapper = loggerWrapper;
        }

        /// <summary>
        /// Main service method. Calls the endpoint specified in the <paramref name="request"/> parameter and ensures a success code.
        /// </summary>
        /// <typeparam name="TResponse">A type of <typeparamref name="TResponse"/> representing the deserialized response from the endpoint.</typeparam>
        /// <param name="request">An <see cref="HttpRequestMessage"/> instance containing the endpoint request.</param>
        /// <returns>A <typeparamref name="TResponse"/> instance containing the HTTP response.</returns>
        public async Task<TResponse> CallEndpointWithRequest<TResponse>(HttpRequestMessage request)
        {
            HttpResponseMessage response = null;
            try
            {
                response = await _httpClientWrapper.SendAsync(request);
                response.EnsureSuccessStatusCode();
            }
            catch (HttpRequestException hx)
            {
                LogWarning($"The response from {request.RequestUri.AbsoluteUri} was unsuccessful: {hx.Message}");

                int retryAttempts = 0;
                while (response != null && response.StatusCode != System.Net.HttpStatusCode.OK)
                {
                    if (response.StatusCode == System.Net.HttpStatusCode.TooManyRequests)
                    {
                        var rateLimitHeaderValues = response.Headers.GetValues("x-ratelimit-reset");
                        if (rateLimitHeaderValues != null && rateLimitHeaderValues.Any())
                        {
                            var resetValue = int.Parse(rateLimitHeaderValues.First());
                            await Task.Delay(resetValue);

                            response = await RetryEndpointWithRequest(request.Clone(), retryAttempts++);
                        }
                        else
                        {
                            // Without the rate limiting headers we can't do informed retries.
                            // Don't just shoot in the dark; let it fail and the DRA can figure it out.
                            break;
                        }
                    }
                    else
                    {
                        // This isn't a rate limiting issue. Let it fail.
                        throw hx;
                    }
                }
            }
            catch (Exception ex)
            {
                LogFatal($"The request to {request.RequestUri.AbsoluteUri} failed and could not be retried.", ex);
                throw;
            }

            var content = await response.Content.ReadAsStringAsync();

            return JsonConvert.DeserializeObject<TResponse>(content);
        }

        private async Task<HttpResponseMessage> RetryEndpointWithRequest(HttpRequestMessage request, int retryAttempts)
        {
            if (retryAttempts >= 3)
            {
                throw new InvalidOperationException($"The request to {request.RequestUri.AbsoluteUri} has been retried too many times. Aborting.");
            }

            LogInformation($"Retrying request to {request.RequestUri.AbsoluteUri} for attempt: {retryAttempts}.");

            var response = await _httpClientWrapper.SendAsync(request);
            return response;
        }

        public void LogFatal(string message, Exception ex)
        {
            _loggerWrapper.Fatal(message, ex);
        }

        public void LogInformation(string message)
        {
            _loggerWrapper.Information(message);
        }

        public void LogWarning(string message)
        {
            _loggerWrapper.Warn(message);
        }
    }
}
