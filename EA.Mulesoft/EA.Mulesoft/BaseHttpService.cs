using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using EA.Mulesoft.Configuration;
using EA.Mulesoft.Extensions;
using Newtonsoft.Json;

namespace EA.Mulesoft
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
        public const string CONTENT_TYPE_JSON = "application/json";

        // Custom header defined by Mulesoft Team.
        // https://confluence.wustl.edu/display/EnterpriseApplications/Mulesoft+-+Dataweave+Samples
        public const string HEADER_CORRELATION_ID = "X-Correlation-ID";

        private readonly ICorrelationIdManager _correlationIdManager;
        private readonly IHttpClientWrapper _httpClientWrapper;
        private readonly ILoggerWrapper<IHttpService> _loggerWrapper;
        private readonly IMulesoftConfigurationProvider _mulesoftConfigurationProvider;

        /// <summary>
        /// Protected constructor. Initializes the <see cref="IHttpClientWrapper"/> implementation through which requests will be made.
        /// </summary>
        /// <param name="httpClientWrapper">An <see cref="IHttpClientWrapper"/> implementation through which requests will be made.</param>
        protected BaseHttpService(IHttpClientWrapper httpClientWrapper,
            ILoggerWrapper<IHttpService> loggerWrapper,
            IMulesoftConfigurationProvider mulesoftConfigurationProvider,
            ICorrelationIdManager correlationIdManager)
        {
            _correlationIdManager = correlationIdManager;
            _httpClientWrapper = httpClientWrapper;
            _loggerWrapper = loggerWrapper;
            _mulesoftConfigurationProvider = mulesoftConfigurationProvider;
        }

        /// <summary>
        /// Main service method. Calls the endpoint specified in the <paramref name="request"/> parameter and ensures a success code.
        /// </summary>
        /// <typeparam name="TResponse">A type of <typeparamref name="TResponse"/> representing the deserialized response from the endpoint.</typeparam>
        /// <param name="request">An <see cref="HttpRequestMessage"/> instance containing the endpoint request.</param>
        /// <returns>A <typeparamref name="TResponse"/> instance containing the HTTP response.</returns>
        public async Task<TResponse> CallEndpointWithRequest<TResponse>(HttpRequestMessage request)
        {
            return await CallEndpointWithRequestRetries<TResponse>(request, 0);
        }

        private async Task<TResponse> CallEndpointWithRequestRetries<TResponse>(HttpRequestMessage request, int retryAttempts)
        {
            string errorResponse;
            if (retryAttempts > (_mulesoftConfigurationProvider.GetConfiguredMulesoftOptions().FailedRequestRetryAttempts ?? 3))
            {
                throw new InvalidOperationException($"Correlation ID {_correlationIdManager.CorrelationId}: The request to {request.RequestUri.AbsoluteUri} has been retried too many times. Aborting after {retryAttempts} Attempts.");
            }

            try
            {
                // Add the correlation ID header for Mulesoft to log with request statistics.
                request.Headers.Add(HEADER_CORRELATION_ID, _correlationIdManager.CorrelationId);

                LogInformation($"Correlation ID {_correlationIdManager.CorrelationId}: Starting call {request.RequestUri?.AbsoluteUri}");

                var response = await _httpClientWrapper.SendAsync(request);

                var content = await response.Content.ReadAsStringAsync();
                if (response.IsSuccessStatusCode)
                {
                    return JsonConvert.DeserializeObject<TResponse>(content);
                }

                errorResponse = content;
                LogWarning($"Correlation ID {_correlationIdManager.CorrelationId}: The response from {request.RequestUri.AbsoluteUri} was unsuccessful: {errorResponse}");
                if (response != null && response.StatusCode != HttpStatusCode.OK)
                {
                    if (response.StatusCode == HttpStatusCode.TooManyRequests)
                    {
                        //Log x-reset headers and retrieve maximum reset value for task.delay
                        var maxResetValue = ParseRateLimitHeaders(response);
                        if (maxResetValue > 0)
                        {
                            LogInformation($"Correlation ID {_correlationIdManager.CorrelationId}: Sleeping {maxResetValue} milliseconds before retry attempt {retryAttempts + 1}");
                            await Task.Delay(maxResetValue);
                            return await CallEndpointWithRequestRetries<TResponse>(request.Clone(), ++retryAttempts);
                        }
                        // Without the rate limiting headers we can't do informed retries.
                        // Don't just shoot in the dark; let it fail and the DRA can figure it out.
                    }
                    if (GetRetryErrorCodes().Contains(response.StatusCode))
                    {
                        var delay = GetRandomDelay();
                        LogInformation($"Correlation ID {_correlationIdManager.CorrelationId}: Sleeping {delay} milliseconds before retry attempt {retryAttempts + 1} after {response.StatusCode}");
                        await Task.Delay(delay);
                        return await CallEndpointWithRequestRetries<TResponse>(request.Clone(), ++retryAttempts);
                    }
                }
            }
            catch (TaskCanceledException ex)
            {
                if (ex.InnerException is TimeoutException)
                {
                    var delay = GetRandomDelay();
                    LogWarning($"Correlation ID {_correlationIdManager.CorrelationId}: The request to {request.RequestUri.AbsoluteUri} timed out but will be retried. Tries: {retryAttempts + 1}");
                    await Task.Delay(delay);
                    return await CallEndpointWithRequestRetries<TResponse>(request.Clone(), ++retryAttempts);
                }
                LogFatal($"Correlation ID {_correlationIdManager.CorrelationId}: The request to {request.RequestUri.AbsoluteUri} failed and could not be retried.", ex);
                errorResponse = ex.Message;
            }
            catch (Exception ex)
            {
                LogFatal($"Correlation ID {_correlationIdManager.CorrelationId}: The request to {request.RequestUri.AbsoluteUri} failed and could not be retried.", ex);
                errorResponse = ex.Message;
            }

            throw new Exception($"Correlation ID {_correlationIdManager.CorrelationId}: {errorResponse}");
        }

        private async Task<HttpResponseMessage> RetryEndpointWithRequest(HttpRequestMessage request, int retryAttempts)
        {
            if (retryAttempts >= (_mulesoftConfigurationProvider.GetConfiguredMulesoftOptions().FailedRequestRetryAttempts ?? 3))
            {
                throw new InvalidOperationException($"Correlation ID {_correlationIdManager.CorrelationId}: The request to {request.RequestUri.AbsoluteUri} has been retried too many times. Aborting after {retryAttempts} retries.");
            }

            LogInformation($"Correlation ID {_correlationIdManager.CorrelationId}: Retrying request to {request.RequestUri.AbsoluteUri} for attempt: {retryAttempts}.");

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

        /// <summary>
        /// Method to log x-ratelimit headers and return the largest x-ratelimit-reset if there are multiple
        /// </summary>
        /// <param name="response"></param>
        /// <returns></returns>
        public int ParseRateLimitHeaders(HttpResponseMessage response)
        {
            var defaultRateLimit = 2000;
            try
            {
                //This should only be called when there is a 429
                var resetRateLimit = response?.Headers.Where(t => t.Key == "x-ratelimit-reset").Select(t => string.Join(",", t.Value)).FirstOrDefault();
                var maxResetRateLimit = response?.Headers.Where(t => t.Key == "x-ratelimit-reset")
                                        .SelectMany(t => t.Value ?? new List<string>())
                                        .Select(t => new { valid = int.TryParse(t, out int value), result = value })
                                        .Max(t => t.result) ?? defaultRateLimit;
                var rateLimit = response?.Headers.Where(t => t.Key == "x-ratelimit-limit").Select(t => string.Join(",", t.Value)).FirstOrDefault();
                var rateLimitRemaining = response?.Headers.Where(t => t.Key == "x-ratelimit-remaining").Select(t => string.Join(",", t.Value)).FirstOrDefault();
                _loggerWrapper.Warn($"Correlation ID {_correlationIdManager.CorrelationId}: Too Many Requests (HTTP 429), x-ratelimit-reset={resetRateLimit},x-ratelimit-limit={rateLimit}, x-ratelimit-remaining={rateLimitRemaining}");
                return maxResetRateLimit;
            }
            catch (Exception ex)
            {
                _loggerWrapper.Warn($"Correlation ID {_correlationIdManager.CorrelationId}: Attempted to parse rate limit headers and encountered error\r\nError:{ex.Message}");
                return defaultRateLimit;
            }
        }

        private HttpStatusCode[] GetRetryErrorCodes()
        {
            var retryCodes = _mulesoftConfigurationProvider.GetConfiguredMulesoftOptions().RetryErrorCodes ?? "";

            return retryCodes.Split(',')
                .Select(s => s.Trim())
                .Select(s => Enum.TryParse<HttpStatusCode>(s, out var code) ? code : (HttpStatusCode?)null)
                .Where(code => code.HasValue)
                .Select(code => code.Value)
                .ToArray();
        }

        private int GetRandomDelay()
        {
            var minDelay = _mulesoftConfigurationProvider.GetConfiguredMulesoftOptions().MinRetryDelay ?? 30000;
            var maxDelay = _mulesoftConfigurationProvider.GetConfiguredMulesoftOptions().MaxRetryDelay ?? 90000;

            return new Random().Next(minDelay, maxDelay);
        }

    }
}
