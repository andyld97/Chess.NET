using System.Threading.Channels;

namespace Chess.NET.Online.Services;

public interface IWebhookQueue
{
    ValueTask EnqueueAsync(WebhookAPI.Webhook.LogLevel level, string message, string category, CancellationToken cancellationToken = default);

    ValueTask EnqueueAsync(Func<Task> webhookAction, CancellationToken cancellationToken = default);
}

public sealed class WebhookQueue : BackgroundService, IWebhookQueue
{
    private readonly Channel<Func<Task>> _queue = Channel.CreateBounded<Func<Task>>(new BoundedChannelOptions(256)
    {
        FullMode = BoundedChannelFullMode.Wait,
        SingleReader = true,
        SingleWriter = false
    });
    private readonly ILogger<WebhookQueue> _logger;
    private readonly IServiceScopeFactory _scopeFactory;

    public WebhookQueue(ILogger<WebhookQueue> logger, IServiceScopeFactory scopeFactory)
    {
        _logger = logger;
        _scopeFactory = scopeFactory;
    }

    public ValueTask EnqueueAsync(WebhookAPI.Webhook.LogLevel level, string message, string category, CancellationToken cancellationToken = default)
    {
        return EnqueueAsync(async () =>
        {
            using var scope = _scopeFactory.CreateScope();
            var webhook = scope.ServiceProvider.GetRequiredService<WebhookAPI.Webhook>();
            await webhook.PostWebHookAsync(level, message, category);
        }, cancellationToken);
    }

    public ValueTask EnqueueAsync(Func<Task> webhookAction, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(webhookAction);
        return _queue.Writer.WriteAsync(webhookAction, cancellationToken);
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await foreach (var webhookAction in _queue.Reader.ReadAllAsync(stoppingToken))
        {
            try
            {
                await webhookAction();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send queued webhook notification.");
            }
        }
    }
}
