using Azure.Messaging.ServiceBus;
using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Threading.Tasks;

namespace PhysOps.Functions
{
    /// <summary>
    /// process dead letter queue
    /// </summary>
    /// <typeparam name="TMessage"></typeparam>
    public class DeadLetterQueueProcessor<TMessage>
    {
        private readonly string _serviceBusConnectionString;

        /// <summary>
        /// process the deadletter queue for a queue or subscription
        /// </summary>
        /// <param name="serviceBusConnectionString">connection string to azure service bus</param>
        public DeadLetterQueueProcessor(string serviceBusConnectionString )
        {
            _serviceBusConnectionString = serviceBusConnectionString;
        }

        /// <summary>
        /// return messages to be requeud
        /// </summary>
        /// <param name="serviceBusQueueName">name of queue or subscription to process</param>
        /// <returns>messages to requeue</returns>
        public async Task<IEnumerable<string>> ReceiveDeadLetterQueueAsync(string serviceBusQueueName)
        {
            // return json of message
            var results = new List<string>();

            // client and receiver for dead letter queue
            var client = new ServiceBusClient(_serviceBusConnectionString);
            var receiver = client.CreateReceiver(serviceBusQueueName,
                new ServiceBusReceiverOptions
                {
                    SubQueue = SubQueue.DeadLetter,
                    ReceiveMode = ServiceBusReceiveMode.ReceiveAndDelete
                });

            // receive all
            while (true)
            {
                // receive, finished when null
                var deadLetter = await receiver.ReceiveMessageAsync(TimeSpan.FromSeconds(5));
                if (deadLetter == null) break;
                var messageBody = deadLetter.Body.ToString();

                // deseriaze the message so that any mal-formed messages are not forwarded to the service
                try
                {
                    _ = JsonSerializer.Deserialize<TMessage>(messageBody);
                    results.Add(messageBody);
                }
                catch 
                {
                    // drop any malformed message...for now...

                }

            }

            return results;
        }
    }
}
