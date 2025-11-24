using EA.Mulesoft.Extensions;
using EA.Mulesoft.SampleProject.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();



builder.Services.AddDbContextPool<IntDbContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnectionString"));
});

builder.Services.AddMulesoft();

builder.Host.UseSerilog((context, services, configuration) => configuration
          .ReadFrom.Configuration(context.Configuration, sectionName: "Serilog")
          .ReadFrom.Services(services));

var app = builder.Build();

using (var scope = app.Services.CreateAsyncScope()) 
{
    var dbContext = scope.ServiceProvider.GetService<IntDbContext>();
    dbContext.Database.EnsureCreated();
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
    
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
