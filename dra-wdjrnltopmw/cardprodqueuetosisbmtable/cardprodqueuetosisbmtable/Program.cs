using CorrelationId;
using CorrelationId.DependencyInjection;
using cardprodqueuetosisbmtable;
using cardprodqueuetosisbmtable.Data;
using cardprodqueuetosisbmtable.Options;
using cardprodqueuetosisbmtable.Startup;
using EA.TaskRunner.Extensions;
using Serilog;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.Extensions.DependencyInjection;
using FluentAssertions.Common;

var builder = WebApplication.CreateBuilder(args);

// API Crosssite for Internal Use
builder.Services.AddCors(o => o.AddPolicy("CORSPolicy", builder =>
{
    builder.AllowAnyOrigin()
           .AllowAnyMethod()
           .AllowAnyHeader();
}));

// Controller routing and testing enablement 
builder.Services.AddMvc(options => options.EnableEndpointRouting = false)
                .AddControllersAsServices(); // this adds the controllers as services to all for DI to resolve them 

//Correlation Id Service
builder.Services.AddDefaultCorrelationId();

//allow dbcontext to be singleton
builder.Services.AddDbContext<IntDbContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("IntegrationConnectionString")), ServiceLifetime.Transient, ServiceLifetime.Singleton);
builder.Services.AddDbContext<BadgeMasterSourceContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("BadgeMasterConnectionString")), ServiceLifetime.Transient, ServiceLifetime.Singleton);
builder.Services.AddDbContext<BadgeMasterReplicaContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("BadgeMasterReplicaConnectionString")), ServiceLifetime.Transient, ServiceLifetime.Singleton);

//DRA Custom Services See: CustomServiceCollectionExtentions.cs
builder.Services.AddProjectServices();

//Task Runner 
builder.Services.AddTask<DRA1>();

//Health Check
builder.Services.AddHealthChecks();

// Configuration Options
builder.Services.Configure<AuthOptions>(builder.Configuration.GetSection(nameof(ApplicationOptions.AuthOptions)));
builder.Services.Configure<DRATaskOptions>(builder.Configuration.GetSection(nameof(ApplicationOptions.DRATaskOptions)));
builder.Services.Configure<DRAFileIOOptions>(builder.Configuration.GetSection(nameof(ApplicationOptions.DRAFileIOOptions)));

// Logging to serilog connected to Splunk
builder.Host.UseSerilog((context, services, configuration) => configuration
          .WriteTo.Console()
          .ReadFrom.Configuration(context.Configuration, sectionName: "Serilog")
          .ReadFrom.Services(services));


// Custom services 
builder = CustomSwagger.AddSwaggerGen(builder);
builder = CustomAuth.AddAuthentication(builder);

// Process Data
// TODO

var app = builder.Build();

using (var scope = app.Services.CreateAsyncScope())
{
    var dbContext = scope.ServiceProvider.GetService<IntDbContext>();
    dbContext?.Database.SetCommandTimeout(builder.Configuration.GetValue<int>("IntDbContextOptions:CommandTimeout"));
    dbContext?.Database.EnsureCreated();

    var badgeMasterSourceDbContext = scope.ServiceProvider.GetService<BadgeMasterSourceContext>();
    badgeMasterSourceDbContext?.Database.SetCommandTimeout(builder.Configuration.GetValue<int>("BadgeMasterSourceDbContextOptions:CommandTimeout"));

    var badgeMasterReplicaDbContext = scope.ServiceProvider.GetService<BadgeMasterReplicaContext>();
    badgeMasterReplicaDbContext?.Database.SetCommandTimeout(builder.Configuration.GetValue<int>("BadgeMasterReplicaDbContextOptions:CommandTimeout"));
}

// Configure the HTTP request pipeline.
app.UseDeveloperExceptionPage();
app.UseHttpsRedirection();
app.UseCors("CORSPolicy");
app.UseSwagger();

var clientid = builder.Configuration["Swagger:ClientID"];
var secret = builder.Configuration["Swagger:Secret"];

app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1.1/swagger.json", "cardprodqueuetosisbmtable v1.1");
    c.OAuthClientId(clientid);
    c.OAuthClientSecret(secret);
});

app.UseCorrelationId();

app.UseAuthentication();
app.UseAuthorization();
app.MapHealthChecks("/drahealth");
app.UseMvc();
app.Run();

// this partial is for the unit tests.
public partial class Program { }