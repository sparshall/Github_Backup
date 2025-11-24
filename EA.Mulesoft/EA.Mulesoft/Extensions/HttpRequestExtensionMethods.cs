using System.Net.Http;

namespace EA.Mulesoft.Extensions
{
    public static class HttpRequestExtensionMethods
    {
        /// <summary>
        /// Clones an <see cref="HttpRequestMessage"/>, including headers, for use in reissuing duplicate requests.
        /// </summary>
        /// <param name="message">An <see cref="HttpRequestMessage"/> instance to be cloned.</param>
        /// <returns>An <see cref="HttpRequestMessage"/> instance containing the cloned properties.</returns>
        public static HttpRequestMessage Clone(this HttpRequestMessage message)
        {
            var request = new HttpRequestMessage(message.Method, message.RequestUri.AbsoluteUri)
            {
                Content = message.Content
            };
            // This will include the correlation ID header. No need to re-add it in a retry.
            message.Headers.ForEach(h => request.Headers.Add(h.Key, h.Value));

            return request;
        }
    }
}
