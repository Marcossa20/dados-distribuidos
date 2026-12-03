using Game.Core;
using Game.Server;
using Microsoft.AspNetCore.Server.Kestrel.Core;

var builder = WebApplication.CreateBuilder(args);
/* 
    1. Cargar configuración de rabbitMQ
    2. Crear instancia de RabbitGameEventPublisher con la configuración cargada.
    3. Llamar a InitializeAsync() para inicializar la conexión y el canal de RabbitMQ.
    4. Resgistrar RabbitGameEventPublisher como singleton en el contenedor de servicios, con el evento de publicación creado.




*/

var serverAddress = Environment.GetEnvironmentVariable("GAME_SERVER_URL") ?? "http://localhost:5000";

builder.WebHost.UseUrls(serverAddress);

builder.WebHost.ConfigureKestrel(options =>
    options.ConfigureEndpointDefaults(endpoint => endpoint.Protocols = HttpProtocols.Http2));

// Servicios gRPC
builder.Services.AddGrpc();

// Singleton para que todas las peticiones usen la misma partida
builder.Services.AddSingleton<IDiceRoller, RandomDiceRoller>();
builder.Services.AddSingleton<GameCoordinator>();

var rabbitOptions = RabbitMqConnectionOptions.FromConfiguration(builder.Configuration);
builder.Services.AddSingleton<IGameEventPublisher>(_ => new RabbitGameEventPublisher(rabbitOptions));

await using var app = builder.Build();
app.MapGrpcService<GameGrpcService>();

app.MapGet("/", () => "Servidor de juego gRPC.");
await app.RunAsync();
