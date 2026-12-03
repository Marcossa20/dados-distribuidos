using Game.Core;
using Game.Server;
using Microsoft.AspNetCore.Server.Kestrel.Core;

var builder = WebApplication.CreateBuilder(args);
// Configuración de RabbitMQ
var rabbitOptions = RabbitMqConnectionOptions.FromConfiguration(builder.Configuration);
var publisher = new RabbitGameEventPublisher(rabbitOptions);
try
{
    await publisher.InitializeAsync();
}
catch (GameEventDeliveryException exception)
{
    // El servidor arranca igual y vuelve a intentar conectar al publicar
    Console.WriteLine(exception.Message);
}

builder.Services.AddSingleton<IGameEventPublisher>(_ => publisher);

var serverAddress = Environment.GetEnvironmentVariable("GAME_SERVER_URL") ?? "http://localhost:5000";

builder.WebHost.UseUrls(serverAddress);

builder.WebHost.ConfigureKestrel(options =>
    options.ConfigureEndpointDefaults(endpoint => endpoint.Protocols = HttpProtocols.Http2));

// Servicios gRPC
builder.Services.AddGrpc();

// Singleton para que todas las peticiones usen la misma partida
builder.Services.AddSingleton<IDiceRoller, RandomDiceRoller>();
builder.Services.AddSingleton<GameCoordinator>();

await using var app = builder.Build();
app.MapGrpcService<GameGrpcService>();

app.MapGet("/", () => "Servidor de juego gRPC.");
await app.RunAsync();
