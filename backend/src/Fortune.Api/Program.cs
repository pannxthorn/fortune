using Fortune.Api;
using Fortune.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("Fortune")
    ?? throw new InvalidOperationException("Connection string 'ConnectionStrings:Fortune' is not set.");

builder.Services.AddApiPipeline(builder.Configuration);
builder.Services.AddHealthChecks();
builder.Services.AddPersistence(connectionString);

var app = builder.Build();

app.UseApiPipeline();
app.MapHealthChecks("/health").DisableRateLimiting();

app.Run();
