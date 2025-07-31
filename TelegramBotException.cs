// =============================================================================
// Author: Vladyslav Zaiets | https://sarmkadan.com
// CTO & Software Architect
// =============================================================================

namespace Zaiets.TelegramBot.Lite;

/// <summary>
/// Thrown when the Telegram Bot API returns a non-OK response or when
/// the HTTP transport layer reports a failure.
/// </summary>
public sealed class TelegramBotException : Exception
{
    /// <summary>Telegram API error code, if available (e.g. 400, 403, 429).</summary>
    public int? ErrorCode { get; }

    /// <summary>Retry-after seconds for rate-limit errors (HTTP 429 / error_code 429).</summary>
    public int? RetryAfter { get; }

    /// <param name="message">Human-readable description from the API response.</param>
    /// <param name="errorCode">API error code returned by Telegram.</param>
    /// <param name="retryAfter">Seconds to wait before retrying (for 429 errors).</param>
    public TelegramBotException(string message, int? errorCode = null, int? retryAfter = null)
        : base(BuildMessage(message, errorCode))
    {
        ErrorCode = errorCode;
        RetryAfter = retryAfter;
    }

    /// <param name="message">Human-readable description.</param>
    /// <param name="inner">Underlying transport exception.</param>
    public TelegramBotException(string message, Exception inner)
        : base(message, inner) { }

    /// <summary>Returns <c>true</c> for rate-limit errors that should be retried.</summary>
    public bool IsRateLimited => ErrorCode == 429;

    /// <summary>Returns <c>true</c> when the bot token is invalid or revoked.</summary>
    public bool IsUnauthorized => ErrorCode == 401;

    /// <summary>Returns <c>true</c> when the target chat or user was not found or blocked the bot.</summary>
    public bool IsForbidden => ErrorCode == 403;

    /// <summary>Returns <c>true</c> for bad request errors (malformed parameters).</summary>
    public bool IsBadRequest => ErrorCode == 400;

    private static string BuildMessage(string description, int? errorCode) =>
        errorCode.HasValue
            ? $"Telegram API error {errorCode}: {description}"
            : description;
}
