using Azure.Messaging.ServiceBus;
using System.IO;
using System.Text.Json;
using System.Threading.Tasks;

using System.Net;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Logging;

namespace PhysOps.Functions
{
    public abstract class FunctionBase<TFunction>
    {

        /// <summary>
        /// logger for isolated process model
        /// </summary>
        protected readonly ILogger _logger;
        protected FunctionBase(ILoggerFactory loggerFactory)
        {
            _logger = loggerFactory.CreateLogger<TFunction>();
        }


        /// <summary>
        /// extract request message from HttpRequest
        /// </summary>
        /// <param name="httpRequest">http request</param>
        /// <returns>instance of TRequest</returns>
        static protected async Task<string> GetRequestBodyAsync(HttpRequestData httpRequest)
        {
            using var reader = new StreamReader(httpRequest.Body);
            return await reader.ReadToEndAsync();
        }

        /// <summary>
        /// extract request message from HttpRequest
        /// </summary>
        /// <typeparam name="TRequest">type of request message</typeparam>
        /// <param name="httpRequest">http request</param>
        /// <param name="memberName">calling member name</param>
        /// <returns>instance of TRequest</returns>
        static protected async Task<TRequest> GetRequestMessageAsync<TRequest>(
            HttpRequestData request,
            [System.Runtime.CompilerServices.CallerMemberName] string memberName = "")
        {
            if (request== null)
                throw new System.ArgumentNullException(nameof(request), "httpRequest is NULL!!!");
            var requestBody = await GetRequestBodyAsync(request);
            return DeserializeMessage<TRequest>(requestBody);
        }

        /// <summary>
        /// extract request message from HttpRequest
        /// </summary>
        /// <typeparam name="TRequest">type of request message</typeparam>
        /// <param name="message">service bus message</param>
        /// <param name="memberName">calling member name</param>
        /// <returns>instance of TRequest</returns>
        static protected TRequest GetRequestMessage<TRequest>(
            ServiceBusReceivedMessage message,
            [System.Runtime.CompilerServices.CallerMemberName] string memberName = "")
        {
            if (message == null)
                throw new System.ArgumentNullException(nameof(message), "message is NULL!!!");
            var requestBody = message.Body.ToString();
            return DeserializeMessage<TRequest>(requestBody);
        }

        /// <summary>
        /// create content result
        /// </summary>
        /// <typeparam name="TResponse">type of response message</typeparam>
        /// <param name="response">response message</param>
        /// <param name="memberName">calling member name</param>
        /// <returns>ContentResult with serialized response as "application/json"</returns>
        static public async Task<HttpResponseData> CreateContentResponseAsync<TResponse>(
            TResponse message,
            HttpRequestData request,
            [System.Runtime.CompilerServices.CallerMemberName] string memberName = "")
        {
            var responseBody = SerializeMessage(message);
            var response = request.CreateResponse(HttpStatusCode.OK);
            response.Headers.Add("Content-Type", "application/json");
            await response.WriteStringAsync(responseBody);
            return response;
        }



        /// <summary>
        /// serialize message
        /// </summary>
        /// <typeparam name="TMEssage">type of message</typeparam>
        /// <returns>instance of TRequest</returns>
        static public string SerializeMessage<TMessage>(TMessage message)
        {
            return JsonSerializer.Serialize(message);
        }


        /// <summary>
        /// serialize message
        /// </summary>
        /// <typeparam name="TMessage">type of message</typeparam>
        /// <returns>instance of TRequest</returns>
        static public TMessage DeserializeMessage<TMessage>(string message)
        {
            return JsonSerializer.Deserialize<TMessage>(message);
        }

    }
}
