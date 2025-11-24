using CorrelationId;
using CorrelationId.DependencyInjection;
using wdhrtobmhubpers;
using wdhrtobmhubpers.Data;
using wdhrtobmhubpers.Options;
using wdhrtobmhubpers.Startup;
using EA.TaskRunner.Extensions;
using Serilog;
using Microsoft.EntityFrameworkCore;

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
builder.Services.AddDbContext<TIntDbContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("TIntConnectionString"));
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
builder.Services.Configure<BulkCopyServiceOptions>(builder.Configuration.GetSection(nameof(ApplicationOptions.BulkCopyServiceOptions)));
builder.Services.Configure<MulesoftManagerOptions>(builder.Configuration.GetSection(nameof(ApplicationOptions.MulesoftManagerOptions)));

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
    var intDbContext = scope.ServiceProvider.GetService<IntDbContext>();
    intDbContext?.Database.SetCommandTimeout(builder.Configuration.GetValue<int>("IntDbContextOptions:CommandTimeout"));
    intDbContext?.Database.EnsureCreated();

    var tintDbContext = scope.ServiceProvider.GetService<TIntDbContext>();
    tintDbContext?.Database.SetCommandTimeout(builder.Configuration.GetValue<int>("TIntDbContextOptions:CommandTimeout"));
    //tintDbContext?.Database.EnsureCreated();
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
    c.SwaggerEndpoint("/swagger/v1.1/swagger.json", "wdhrtobmhubpers v1.1");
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