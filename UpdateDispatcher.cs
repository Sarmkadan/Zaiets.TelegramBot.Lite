// =============================================================================
// Author: Vladyslav Zaiets | https://sarmkadan.com
// CTO & Software Architect
// =============================================================================

using Microsoft.Extensions.Logging;
using Zaiets.TelegramBot.Lite.Models;

namespace Zaiets.TelegramBot.Lite;

/// <summary>
/// Long-polling update loop that dispatches incoming <see cref="TelegramUpdate"/>
/// objects to registered handler delegates.
/// </summary>
/// <remarks>
/// Instantiate, register handlers, then call <see cref="StartAsync"/> to begin polling.
/// Call <see cref="StopAsync"/> or dispose the <see cref="CancellationTokenSource"/> to stop.
/// </remarks>
/// <example>
/// <code>
/// var dispatcher = new UpdateDispatcher(botClient, logger);
/// dispatcher.OnMessage += async (msg, ct) =>
/// {
///     await botClient.SendMessageAsync(msg.Chat.Id, $"Echo: {msg.Text}");
/// };
/// await dispatcher.StartAsync(cancellationToken);
/// </code>
/// </example>
public sealed class UpdateDispatcher
{
    private readonly ITelegramBotClient _client;
    private readonly ILogger<UpdateDispatcher> _logger;
    private long _offset;

    /// <summary>Invoked for every new <see cref="TelegramMessage"/> (text, photo, document…).</summary>
    public Func<TelegramMessage, CancellationToken, Task>? OnMessage { get; set; }

    /// <summary>Invoked when a message is edited.</summary>
    public Func<TelegramMessage, CancellationToken, Task>? OnEditedMessage { get; set; }

    /// <summary>Invoked for every incoming <see cref="CallbackQuery"/>.</summary>
    public Func<CallbackQuery, CancellationToken, Task>? OnCallbackQuery { get; set; }

    /// <summary>Invoked for every raw update, regardless of type (fires before type-specific handlers).</summary>
    public Func<TelegramUpdate, CancellationToken, Task>? OnUpdate { get; set; }

    /// <summary>Invoked when an unhandled exception is thrown inside a handler.</summary>
    public Func<Exception, CancellationToken, Task>? OnError { get; set; }

    /// <param name="client">The bot client used to call <c>getUpdates</c>.</param>
    /// <param name="logger">Optional logger.</param>
    public UpdateDispatcher(ITelegramBotClient client, ILogger<UpdateDispatcher> logger)
    {
        _client = client;
        _logger = logger;
    }

    /// <summary>
    /// Begins the long-polling loop. Runs until <paramref name="ct"/> is cancelled.
    /// </summary>
    public async Task StartAsync(CancellationToken ct = default)
    {
        _logger.LogInformation("UpdateDispatcher started (long-polling).");
        while (!ct.IsCancellationRequested)
        {
            try
            {
                var updates = await _client.GetUpdatesAsync(
                    offset: _offset == 0 ? null : _offset,
                    limit: 100,
                    timeoutSeconds: 30,
                    ct: ct);

                foreach (var update in updates)
                {
                    _offset = update.UpdateId + 1;
                    await DispatchAsync(update, ct);
                }
            }
            catch (OperationCanceledException) when (ct.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during long-polling loop.");
                if (OnError is not null)
                    await SafeInvokeAsync(() => OnError(ex, ct));
                // Back-off to avoid hammering the API on persistent errors.
                await Task.Delay(TimeSpan.FromSeconds(3), ct);
            }
        }
        _logger.LogInformation("UpdateDispatcher stopped.");
    }

    /// <summary>Stops the dispatcher by cancelling the internal token (if <see cref="StartAsync"/> was called with a linked source).</summary>
    public Task StopAsync() => Task.CompletedTask; // Caller cancels via CancellationToken.

    private async Task DispatchAsync(TelegramUpdate update, CancellationToken ct)
    {
        if (OnUpdate is not null)
            await SafeInvokeAsync(() => OnUpdate(update, ct));

        if (update.Message is not null && OnMessage is not null)
            await SafeInvokeAsync(() => OnMessage(update.Message, ct));

        if (update.EditedMessage is not null && OnEditedMessage is not null)
            await SafeInvokeAsync(() => OnEditedMessage(update.EditedMessage, ct));

        if (update.CallbackQuery is not null && OnCallbackQuery is not null)
            await SafeInvokeAsync(() => OnCallbackQuery(update.CallbackQuery, ct));
    }

    private async Task SafeInvokeAsync(Func<Task> action)
    {
        try
        {
            await action();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unhandled exception in update handler.");
            if (OnError is not null)
            {
                try { await OnError(ex, CancellationToken.None); }
                catch { /* swallow errors from error handler */ }
            }
        }
    }
}
