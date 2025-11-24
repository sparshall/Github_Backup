using System.Net;
using Microsoft.Extensions.Logging;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;

using PhysOps.Messages.BadgeMaster;

namespace PhysOps.Functions.CardProduction
{
    /// <summary>
    /// publish a cardproductioncredentialsissued on the service bus topic CredentialsIssued
    /// </summary>
    public class CardProductionFunctions : FunctionBase<CardProductionFunctions>
    {
        /// <summary>
        /// construct with logger
        /// </summary>
        public CardProductionFunctions(ILoggerFactory loggerFactory) : base(loggerFactory)
        {
        }

        [Function(nameof(CardProductionPublishCredentialsIssued))]
        public CardProductionPublishCredentialsIssuedOutput CardProductionPublishCredentialsIssued(
            [HttpTrigger(AuthorizationLevel.Function, "get", "post", Route = null)] HttpRequestData request)
        {
            // cardId is required
            var cardId = request.Query["cardId"];
            if (string.IsNullOrEmpty(cardId))
                return new CardProductionPublishCredentialsIssuedOutput() { Response = request.CreateResponse(HttpStatusCode.BadRequest) };

            // queue the message and return ok
            return new CardProductionPublishCredentialsIssuedOutput()
            {
                Response = request.CreateResponse(HttpStatusCode.OK),
                Message = //new ServiceBusMessage(
                    SerializeMessage(
                        new BadgeMasterReplicateMessage()
                        {
                            CardId = cardId
                        })
            };
        }
    }

    /// <summary>
    /// multiple output type for CardProductionPublishCredentialsIssued
    /// </summary>
    public class CardProductionPublishCredentialsIssuedOutput
    {
        public HttpResponseData Response { get; set; }

        [ServiceBusOutput("cardproductioncredentialsissuedtop", EntityType = ServiceBusEntityType.Topic, Connection = "functions-servicebusconnectionstring")]
        public string Message { get; set; }
    }

}
