using System;
using System.Net;
using System.Net.Http;
using EA.Maximo.Wrappers;
using Moq;

namespace EA.Maximo.Tests
{
    public abstract class BaseTestSetup<TEntity>
            where TEntity : class, new()
    {
        public const string EXCEPTION = "some value";
        public const string URL = "http://some.url?query=something";

        protected HttpRequestMessage SetupRequestmessage(string absoluteUri)
        {
            var httpRequestMessage = new HttpRequestMessage
            {
                RequestUri = new Uri(absoluteUri)
            };

            return httpRequestMessage;
        }

        protected HttpResponseMessage SetupResponseMessage(HttpStatusCode statusCode)
        {
            var httpResponseMessage = new HttpResponseMessage
            {
                StatusCode = statusCode
            };

            if (statusCode == HttpStatusCode.TooManyRequests)
            {
                httpResponseMessage.Headers.Add("x-ratelimit-reset", "1000"); // Retry delay.
            }

            return httpResponseMessage;
        }

        protected Mock<ILoggerWrapper<TService>> SetupLoggerWrapper<TService>(bool throwsException = false)
            where TService : class
        {
            var mockLogger = new Mock<ILoggerWrapper<TService>>();
            if (throwsException)
            {
                var exception = new Exception(EXCEPTION);
                mockLogger.Setup(x => x.Fatal(It.IsAny<string>(), It.IsAny<Exception>())).Throws(exception);
                mockLogger.Setup(x => x.Information(It.IsAny<string>())).Throws(exception);
                mockLogger.Setup(x => x.Warn(It.IsAny<string>())).Throws(exception);
            }
            else
            {
                mockLogger.Setup(x => x.Fatal(It.IsAny<string>(), It.IsAny<Exception>())).Verifiable();
                mockLogger.Setup(x => x.Information(It.IsAny<string>())).Verifiable();
                mockLogger.Setup(x => x.Warn(It.IsAny<string>())).Verifiable();
            }

            return mockLogger;
        }
    }
}
