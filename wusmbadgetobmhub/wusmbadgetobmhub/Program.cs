using CorrelationId;
using CorrelationId.DependencyInjection;
using wusmbadgetobmhub;
using wusmbadgetobmhub.Data;
using wusmbadgetobmhub.Options;
using wusmbadgetobmhub.Startup;
using EA.TaskRunner.Extensions;
using Serilog;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore.Scaffolding;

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

builder.Services.AddDbContext<IntDbContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("IntegrationConnectionString"));
});

builder.Services.AddDbContext<BadgeMasterDbContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("DestinationConnectionString"));
});

builder.Services.AddDbContext<LenelDbContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("SourceConnectionString"));
    
});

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
    var intdbContext = scope.ServiceProvider.GetService<IntDbContext>();
    intdbContext?.Database.SetCommandTimeout(builder.Configuration.GetValue<int>("IntDbContextOptions:CommandTimeout"));
    intdbContext?.Database.EnsureCreated();
   

    var destdbContext = scope.ServiceProvider.GetService<BadgeMasterDbContext>();
    destdbContext?.Database.SetCommandTimeout(builder.Configuration.GetValue<int>("DestDbContextOptions:CommandTimeout"));

    var leneldbContext = scope.ServiceProvider.GetService<LenelDbContext>();
    leneldbContext?.Database.SetCommandTimeout(builder.Configuration.GetValue<int>("SrcDbContextOptions:CommandTimeout"));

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
    c.SwaggerEndpoint("/swagger/v1.1/swagger.json", "wusmbadgetobmhub v1.1");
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