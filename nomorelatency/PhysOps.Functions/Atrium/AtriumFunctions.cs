using System.Net;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Azure.Messaging.ServiceBus;
using PhysOps.Messages.CardProduction;
using System.Collections.Generic;
using System.Linq;
using PhysOps.Services.Atrium;
using PhysOps.Messages.Atrium;
using PhysOps.Data.BadgeMasterSource;
using System;

namespace PhysOps.Functions.BadgeMaster
{
    /// <summary>
    /// functions to update a person in atrium
    /// </summary>
    public class AtriumFunctions : FunctionBase<AtriumFunctions>
    {
        private readonly IAtriumService _atriumService;
        private readonly BadgeMasterSourceContext _badgeMasterSourceContext;
        private readonly DeadLetterQueueProcessor<CardProductionCredentialsIssuedMessage> _deadLetterQueueProcessor;

        public AtriumFunctions(
            IAtriumService atriumService, 
            BadgeMasterSourceContext badgeMasterSourceContext,
            DeadLetterQueueProcessor<CardProductionCredentialsIssuedMessage> deadLetterQueueProcessor,
            ILoggerFactory loggerFactory) : base(loggerFactory)
        {
            _atriumService = atriumService;
            _badgeMasterSourceContext = badgeMasterSourceContext;
            _deadLetterQueueProcessor = deadLetterQueueProcessor;
        }

        /// <summary>
        ///  change person badging
        /// </summary>
        private async Task UpdatePerson(PersonChangedMessage personBadgingChangedMessage)
        {   // transition from messaging model to domain model
            await _atriumService.UpdatePerson(personBadgingChangedMessage.WuPeopleId);
        }

        /// <summary>
        /// change person badging on receipt of message
        /// </summary>
        /// <param name="log"></param>
        /// <returns></returns>
        [Function(nameof(AtriumOnPersonChanged))]
        public async Task AtriumOnPersonChanged(
            [ServiceBusTrigger("atriumpersonchangedque",Connection="functions-servicebusconnectionstring",IsSessionsEnabled = false)]
            ServiceBusReceivedMessage message)
        {
            var request = GetRequestMessage<PersonChangedMessage>(message);
            await UpdatePerson(request);

        }

        /// <summary>
        /// queue change person badging message upon receipt of credentials issued
        /// </summary>
        /// <param name="queued"></param>
        /// <param name="log"></param>
        /// <returns></returns>
        [Function(nameof(AtriumOnCredentialsIssued))]
        [ServiceBusOutput("atriumpersonchangedque", EntityType = ServiceBusEntityType.Queue, Connection = "functions-servicebusconnectionstring")]
        public string AtriumOnCredentialsIssued(
            [ServiceBusTrigger("cardproductioncredentialsissuedtop","atriumpersonchangedsub",Connection="functions-servicebusconnectionstring", IsSessionsEnabled = false)]
            ServiceBusReceivedMessage message)
        {
            var request = GetRequestMessage<CardProductionCredentialsIssuedMessage>(message);

            // get wupeopleid for this card id
            // get person from badgemaster
            var person =
                _badgeMasterSourceContext.Source
                    .Where(p => p.CardId == request.CardId)
                    .FirstOrDefault()
                    ?? throw new Exception($"Failed to retrieve card '{request.CardId}' from source badgemaster table.");

            // ignore contractors and guests who don't originate in workday
            if (person.WuPeopleId == null)
                return null;

            // send message
            return SerializeMessage(
                    new PersonChangedMessage()
                    {
                        WuPeopleId = person.WuPeopleId.Value
                    });
        }

        /// <summary>
        /// queue badgemaster replicate message (http)
        /// </summary>
        [Function(nameof(AtriumQueuePersonChanged))]
        public AtriumQueuePersonChangedOutput AtriumQueuePersonChanged(
            [HttpTrigger(AuthorizationLevel.Function, "get", "post", Route = null)] HttpRequestData request)
        {
            // wupeopleid is required
            var wuPeopleIdAsString = request.Query["wupeopleid"];
            if (string.IsNullOrEmpty(wuPeopleIdAsString))
                return new AtriumQueuePersonChangedOutput() { Response = request.CreateResponse(HttpStatusCode.BadRequest) };

            if ( !int.TryParse(wuPeopleIdAsString, out int wuPeopleId ))
                return new AtriumQueuePersonChangedOutput() { Response = request.CreateResponse(HttpStatusCode.BadRequest) };

            // queue the message and return ok
            return new AtriumQueuePersonChangedOutput()
            {
                Response = request.CreateResponse(HttpStatusCode.OK),
                Messages = new List<string>() {
                    SerializeMessage(
                        new PersonChangedMessage()
                        {
                            WuPeopleId = wuPeopleId
                        })
                    }
            };
        }

        /// <summary>
        /// queue badgemaster replay replicate message (http)
        /// </summary>
        [Function(nameof(AtriumReplayPersonChanged))]
        public async Task<AtriumQueuePersonChangedOutput> AtriumReplayPersonChanged(
            [HttpTrigger(AuthorizationLevel.Function, "get", "post", Route = null)] HttpRequestData request)
        {
            return new AtriumQueuePersonChangedOutput()
            {
                Response = request.CreateResponse(HttpStatusCode.OK),
                Messages = (await _deadLetterQueueProcessor.ReceiveDeadLetterQueueAsync("atriumpersonchangedsub")).ToList()
            };
            
        }
    }


    /// <summary>
    /// multiple output type for BadgeMasterQueueReplicate
    /// </summary>
    public class AtriumQueuePersonChangedOutput
    {
        public HttpResponseData Response { get; set; }

        [ServiceBusOutput("atriumpersonbadgingchangedque", EntityType = ServiceBusEntityType.Queue, Connection = "functions-servicebusconnectionstring")]
        public IEnumerable<string> Messages { get; set; }
    }
}
