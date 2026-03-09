using RabbitMQ.Client;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();

// Tilføj RabbitMQ forbindelse som en Singleton (husk at installere RabbitMQ.Client)
// Vi bruger en Singleton her, så forbindelsen genbruges på tværs af alle anmodninger.
builder.Services.AddSingleton<IConnection>(sp =>
{
    var factory = new ConnectionFactory { HostName = "localhost" };
    // Bemærk: I en rigtig applikation ville vi bruge await sp.CreateConnectionAsync(), 
    // men her holder vi det simpelt til illustration af DI.
    return factory.CreateConnectionAsync().GetAwaiter().GetResult();
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
