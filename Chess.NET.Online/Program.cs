using Chess.NET.Online;
using Chess.NET.Online.Services;
using Microsoft.AspNetCore.SignalR;
using WebhookAPI;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddSignalR();

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddSingleton<IUserIdProvider, ClientIdUserIdProvider>();
builder.Services.AddSingleton<IMatchMakingService, MatchMakingService>();
builder.Services.AddSingleton<IGameService, GameService>();
builder.Services.AddSingleton<WebhookQueue>();
builder.Services.AddSingleton<IWebhookQueue>(serviceProvider => serviceProvider.GetRequiredService<WebhookQueue>());
builder.Services.AddHostedService(serviceProvider => serviceProvider.GetRequiredService<WebhookQueue>());

string? url = builder.Configuration.GetSection("Webhook").GetValue<string>("Url");
builder.Services.AddWebHookService(new WebhookOptions() { Application = "Chess.NET", Retry = true, Url = url });

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseAuthorization();

app.MapControllers();
app.MapHub<GameHub>("/hubs/game");

app.Run();
