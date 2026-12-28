using Fortune.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("Fortune")
    ?? throw new InvalidOperationException("Connection string 'ConnectionStrings:Fortune' is not set.");

builder.Services.AddHealthChecks();
builder.Services.AddPersistence(connectionString);

var app = builder.Build();

app.MapHealthChecks("/health");

app.Run();
