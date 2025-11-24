using System.Net;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Azure.Messaging.ServiceBus;
using PhysOps.Messages.BadgeMaster;
using PhysOps.Services.BadgeMaster;
using PhysOps.Messages.CardProduction;
using System.Collections.Generic;
using System.Linq;

namespace PhysOps.Functions.BadgeMaster
{
    /// <summary>
    /// functions to replicate badgemaster
    /// </summary>
    public class BadgeMasterFunctions : FunctionBase<BadgeMasterFunctions>
    {
        private readonly IBadgeMasterReplicationService _badgeMmasterReplicationService;
        private readonly DeadLetterQueueProcessor<CardProductionCredentialsIssuedMessage> _deadLetterQueueProcessor;

        public BadgeMasterFunctions(
            IBadgeMasterReplicationService badgeMasterReplicationService, 
            DeadLetterQueueProcessor<CardProductionCredentialsIssuedMessage> deadLetterQueueProcessor,
            ILoggerFactory loggerFactory) : base(loggerFactory)
        {
            _badgeMmasterReplicationService = badgeMasterReplicationService;
            _deadLetterQueueProcessor = deadLetterQueueProcessor;
        }

        /// <summary>
        /// replicate badgemaster 
        /// </summary>
        /// <param name="identNo">row to replicate</param>
        private async Task ReplicateBadgeMaster(BadgeMasterReplicateMessage badgeMasterReplicateMessage)
        {
            await _badgeMmasterReplicationService.ReplicateBadgeMaster(badgeMasterReplicateMessage.CardId);
        }

        /// <summary>
        /// replicate badgemaster upon receipt of replication message
        /// </summary>
        /// <param name="log"></param>
        /// <returns></returns>
        [Function(nameof(BadgeMasterOnReplicate))]
        public async Task BadgeMasterOnReplicate(
            [ServiceBusTrigger("badgemasterreplicateque",Connection="functions-servicebusconnectionstring",IsSessionsEnabled = false)]
            ServiceBusReceivedMessage message)
        {
            var request = GetRequestMessage<BadgeMasterReplicateMessage>(message);
            await ReplicateBadgeMaster(request);

        }

        /// <summary>
        /// queue badgemaster replicate message upon receipt of credentials issued
        /// </summary>
        /// <param name="queued"></param>
        /// <param name="log"></param>
        /// <returns></returns>
        [Function(nameof(BadgeMasterOnCredentialsIssued))]
        [ServiceBusOutput("badgemasterreplicateque", EntityType = ServiceBusEntityType.Queue, Connection = "functions-servicebusconnectionstring")]
        public string BadgeMasterOnCredentialsIssued(
            [ServiceBusTrigger("cardproductioncredentialsissuedtop","badgemastercredentialsissuedsub",Connection="functions-servicebusconnectionstring", IsSessionsEnabled = false)]
            ServiceBusReceivedMessage message)
        {
            var request = GetRequestMessage<BadgeMasterReplicateMessage>(message);
            return SerializeMessage(
                    new BadgeMasterReplicateMessage()
                    {
                        CardId = request.CardId
                    });
        }

        /// <summary>
        /// queue badgemaster replicate message (http)
        /// </summary>
        [Function(nameof(BadgeMasterQueueReplicate))]
        public BadgeMasterQueueReplicateOutput BadgeMasterQueueReplicate(
            [HttpTrigger(AuthorizationLevel.Function, "get", "post", Route = null)] HttpRequestData request)
        {
            // cardId is required
            var cardId = request.Query["cardId"];
            if (string.IsNullOrEmpty(cardId))
                return new BadgeMasterQueueReplicateOutput() { Response = request.CreateResponse(HttpStatusCode.BadRequest) };

            // queue the message and return ok
            return new BadgeMasterQueueReplicateOutput()
            {
                Response = request.CreateResponse(HttpStatusCode.OK),
                Messages = new List<string>() {
                    SerializeMessage(
                        new BadgeMasterReplicateMessage()
                        {
                            CardId = cardId
                        })
                    }
            };
        }

        /// <summary>
        /// queue badgemaster replay replicate message (http)
        /// </summary>
        [Function(nameof(BadgeMasterReplayReplicate))]
        public async Task<BadgeMasterQueueReplicateOutput> BadgeMasterReplayReplicate(
            [HttpTrigger(AuthorizationLevel.Function, "get", "post", Route = null)] HttpRequestData request)
        {
            return new BadgeMasterQueueReplicateOutput()
            {
                Response = request.CreateResponse(HttpStatusCode.OK),
                Messages = (await _deadLetterQueueProcessor.ReceiveDeadLetterQueueAsync("badgemasterreplicateque")).ToList()
            };
            
        }
    }


    /// <summary>
    /// multiple output type for BadgeMasterQueueReplicate
    /// </summary>
    public class BadgeMasterQueueReplicateOutput
    {
        public HttpResponseData Response { get; set; }

        [ServiceBusOutput("badgemasterreplicateque", EntityType = ServiceBusEntityType.Queue, Connection = "functions-servicebusconnectionstring")]
        public IEnumerable<string> Messages { get; set; }
    }
}
