using System;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using EA.Mulesoft.Configuration;
using EA.Mulesoft.Tests.Fakes;
using EA.Mulesoft.Wrappers;
using Microsoft.EntityFrameworkCore;
using Moq;

namespace EA.Mulesoft.Tests
{
    public abstract class BaseTestSetup<TEntity>
            where TEntity : class, new()
    {
        public const string EXCEPTION = "some value";
        public const string URL = "http://some.url?query=something";

        protected IMulesoftConfigurationProvider SetupConfigurationProvider(int failedRequestRetryAttempts = 3)
        {
            var mockProvider = new Mock<IMulesoftConfigurationProvider>();
            mockProvider.Setup(x => x.GetConfiguredMulesoftOptions())
                .Returns(new MulesoftOptions
                {
                    BaseUrlKey = "baseUrlKey",
                    FailedRequestRetryAttempts = failedRequestRetryAttempts,
                    ScopeKey = "scopeKey",
                    Authorization = new Configuration.Authorization
                    {
                        AuthorityKey = "authorityKey",
                        ClientIdKey = "clientIdKey",
                        SecretKey = "secretKey"
                    }
                });

            return mockProvider.Object;
        }

        protected FakeDbContext SetupDbContext(bool throwsException = false)
        {
            var context = new FakeDbContext();
            if (throwsException)
            {
                context
                    .Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()))
                    .Throws(new Exception(EXCEPTION));
            }
            else
            {
                context
                    .Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()))
                    .Returns(Task.FromResult(0));
            }

            DbContextWrapper<TEntity>.GetTransientDbContext = (DbContext) =>
            {
                var wrapper = SetupDbContextWrapper(context);
                if (throwsException)
                {
                    wrapper
                        .Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()))
                        .Throws(new Exception(EXCEPTION));
                }
                else
                {
                    wrapper
                        .Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()))
                        .Returns(Task.FromResult(0));
                }
                return wrapper.Object;
            };

            return context;
        }

        protected FakeDbContext SetupDbContext<TOverride>(bool throwsException = false)
            where TOverride : class, new()
        {
            var context = new FakeDbContext();
            if (throwsException)
            {
                context
                    .Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()))
                    .Throws(new Exception(EXCEPTION));
            }
            else
            {
                context
                    .Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()))
                    .Returns(Task.FromResult(0));
            }

            DbContextWrapper<TOverride>.GetTransientDbContext = (DbContext) =>
            {
                var wrapper = SetupDbContextWrapper<TOverride>(context);
                if (throwsException)
                {
                    wrapper
                        .Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()))
                        .Throws(new Exception(EXCEPTION));
                }
                else
                {
                    wrapper
                        .Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()))
                        .Returns(Task.FromResult(0));
                }
                return wrapper.Object;
            };

            return context;
        }

        protected Mock<DbContextWrapper<TEntity>> SetupDbContextWrapper(DbContext context)
        {
            var wrapper = new Mock<DbContextWrapper<TEntity>>(context);

            var facade = new FakeDatabaseFacade(wrapper.Object);

            wrapper.Setup(x => x.Database).Returns(facade);

            var set = new Mock<DbSet<TEntity>>();
            set
                .Setup(x => x.Find(It.IsAny<object>()))
                .Returns(new TEntity());

            wrapper.Setup(x => x.Set<TEntity>()).Returns(set.Object);

            return wrapper;
        }

        protected Mock<DbContextWrapper<TOverride>> SetupDbContextWrapper<TOverride>(DbContext context)
            where TOverride : class, new()
        {
            var wrapper = new Mock<DbContextWrapper<TOverride>>(context);

            var facade = new FakeDatabaseFacade(wrapper.Object);

            wrapper.Setup(x => x.Database).Returns(facade);

            var set = new Mock<DbSet<TOverride>>();
            set
                .Setup(x => x.Find(It.IsAny<object>()))
                .Returns(new TOverride());

            wrapper.Setup(x => x.Set<TOverride>()).Returns(set.Object);

            return wrapper;
        }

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
