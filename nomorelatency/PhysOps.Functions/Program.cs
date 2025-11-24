using EA.Atrium.Clients;
using EA.Atrium.Options;
using EA.Atrium.Services.Person;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using PhysOps.Data.BadgeMasterReplica;
using PhysOps.Data.BadgeMasterSource;
using PhysOps.Functions;
using PhysOps.Messages.CardProduction;
using PhysOps.Services.Atrium;
using PhysOps.Services.BadgeMaster;
using System;

var host = new HostBuilder()
    .ConfigureFunctionsWorkerDefaults()
    
    .ConfigureServices(services =>
        {

            registerServices();
            registerDeadLetterProcessors();
            registerDbContexts();
            return;

            void registerServices()
            {
                services.AddScoped<AtriumAPIOptions>(o => new AtriumAPIOptions()
                {
                    BaseUrlKey = Environment.GetEnvironmentVariable("atrium-baseurl"),
                    UsernameKey = Environment.GetEnvironmentVariable("atrium-username"),
                    PasswordKey = Environment.GetEnvironmentVariable("atrium-password")
                });
                services.AddScoped<IAtriumAPIClient, AtriumAPIClient>();
                services.AddScoped<IAtriumPersonService, AtriumPersonService>();
                services.AddScoped<IAtriumService, AtriumService>();
                services.AddScoped<IBadgeMasterReplicationService, BadgeMasterReplicationService>();
            }

            void registerDeadLetterProcessors()
            {
                services.AddSingleton<DeadLetterQueueProcessor<CardProductionCredentialsIssuedMessage>>(
                    dlq => new DeadLetterQueueProcessor<CardProductionCredentialsIssuedMessage>(Environment.GetEnvironmentVariable("functions-servicebusconnectionstring"))
                    );
            }

            void registerDbContexts()
            {
                // db context for source
                services.AddDbContext<BadgeMasterSourceContext>(options =>
                {
                    var connectionString = Environment.GetEnvironmentVariable("BadgeMasterSourceConnection");
                    options.UseSqlServer(connectionString);
                });

                // db context for replica
                services.AddDbContext<BadgeMasterReplicaContext>(options =>
                {
                    var connectionString = Environment.GetEnvironmentVariable("BadgeMasterReplicaConnection");
                    options.UseSqlServer(connectionString);
                });
            }
        } )
    .Build();

host.Run();