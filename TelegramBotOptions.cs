// =============================================================================
// Author: Vladyslav Zaiets | https://sarmkadan.com
// CTO & Software Architect
// =============================================================================

namespace Zaiets.TelegramBot.Lite;

/// <summary>Configuration options for <see cref="TelegramBotClient"/>.</summary>
public sealed class TelegramBotOptions
{
    /// <summary>
    /// The Telegram Bot API token obtained from @BotFather.
    /// Format: <c>123456789:AABBCCDDaabbccdd...</c>
    /// </summary>
    public string Token { get; set; } = string.Empty;

    /// <summary>
    /// Base URL for the Telegram Bot API.
    /// Override when using a local Bot API server.
    /// Default: <c>https://api.telegram.org</c>
    /// </summary>
    public string BaseUrl { get; set; } = "https://api.telegram.org";

    /// <summary>
    /// Timeout for HTTP requests. Default: 30 seconds.
    /// Long-polling requests override this individually.
    /// </summary>
    public TimeSpan HttpTimeout { get; set; } = TimeSpan.FromSeconds(30);

    /// <summary>
    /// Timeout for long-polling <c>getUpdates</c> calls. Default: 60 seconds.
    /// Telegram recommends values up to 50–60 s.
    /// </summary>
    public TimeSpan LongPollingTimeout { get; set; } = TimeSpan.FromSeconds(60);

    /// <summary>
    /// Maximum number of updates to be retrieved per <c>getUpdates</c> call. 1–100.
    /// Default: 100.
    /// </summary>
    public int MaxUpdatesPerRequest { get; set; } = 100;

    /// <summary>
    /// Parse mode applied to all outgoing messages unless overridden per-call.
    /// Supported values: <c>Markdown</c>, <c>MarkdownV2</c>, <c>HTML</c>, or <c>null</c> (plain text).
    /// Default: <c>HTML</c>.
    /// </summary>
    public string? DefaultParseMode { get; set; } = "HTML";

    /// <summary>Validates that the required <see cref="Token"/> value is present.</summary>
    /// <exception cref="InvalidOperationException">Thrown when Token is empty or null.</exception>
    public void Validate()
    {
        if (string.IsNullOrWhiteSpace(Token))
            throw new InvalidOperationException(
                "TelegramBotOptions.Token must be set. Obtain a token from @BotFather on Telegram.");
    }
}
