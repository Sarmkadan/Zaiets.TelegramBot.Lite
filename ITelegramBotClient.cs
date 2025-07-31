// =============================================================================
// Author: Vladyslav Zaiets | https://sarmkadan.com
// CTO & Software Architect
// =============================================================================

using Zaiets.TelegramBot.Lite.Keyboards;
using Zaiets.TelegramBot.Lite.Models;
using Zaiets.TelegramBot.Lite.Webhooks;

namespace Zaiets.TelegramBot.Lite;

/// <summary>Contract for the Telegram Bot API client.</summary>
public interface ITelegramBotClient
{
    // ── Bot info ─────────────────────────────────────────────────────────────

    /// <summary>Returns basic information about the bot.</summary>
    Task<TelegramUser> GetMeAsync(CancellationToken ct = default);

    // ── Messaging ────────────────────────────────────────────────────────────

    /// <summary>Sends a text message to the specified chat.</summary>
    Task<TelegramMessage> SendMessageAsync(
        long chatId,
        string text,
        string? parseMode = null,
        object? replyMarkup = null,
        long? replyToMessageId = null,
        bool disableWebPagePreview = false,
        bool disableNotification = false,
        CancellationToken ct = default);

    /// <summary>Edits the text of a previously sent message.</summary>
    Task<TelegramMessage> EditMessageTextAsync(
        long chatId,
        long messageId,
        string text,
        string? parseMode = null,
        object? replyMarkup = null,
        CancellationToken ct = default);

    /// <summary>Deletes a message.</summary>
    Task DeleteMessageAsync(long chatId, long messageId, CancellationToken ct = default);

    /// <summary>Forwards a message from one chat to another.</summary>
    Task<TelegramMessage> ForwardMessageAsync(
        long chatId,
        long fromChatId,
        long messageId,
        bool disableNotification = false,
        CancellationToken ct = default);

    // ── Media ────────────────────────────────────────────────────────────────

    /// <summary>Sends a photo from a stream or a file_id / URL.</summary>
    Task<TelegramMessage> SendPhotoAsync(
        long chatId,
        Stream photo,
        string fileName,
        string? caption = null,
        string? parseMode = null,
        object? replyMarkup = null,
        CancellationToken ct = default);

    /// <summary>Sends a photo using an existing Telegram <paramref name="fileIdOrUrl"/>.</summary>
    Task<TelegramMessage> SendPhotoAsync(
        long chatId,
        string fileIdOrUrl,
        string? caption = null,
        string? parseMode = null,
        object? replyMarkup = null,
        CancellationToken ct = default);

    /// <summary>Sends a document (any file) from a stream.</summary>
    Task<TelegramMessage> SendDocumentAsync(
        long chatId,
        Stream document,
        string fileName,
        string? caption = null,
        string? parseMode = null,
        object? replyMarkup = null,
        CancellationToken ct = default);

    /// <summary>Sends a document using an existing Telegram <paramref name="fileIdOrUrl"/>.</summary>
    Task<TelegramMessage> SendDocumentAsync(
        long chatId,
        string fileIdOrUrl,
        string? caption = null,
        string? parseMode = null,
        object? replyMarkup = null,
        CancellationToken ct = default);

    // ── Chat actions ─────────────────────────────────────────────────────────

    /// <summary>
    /// Sends a chat action indicator (e.g. "typing…", "uploading photo").
    /// Valid values: <c>typing</c>, <c>upload_photo</c>, <c>record_video</c>,
    /// <c>upload_video</c>, <c>upload_document</c>, etc.
    /// </summary>
    Task SendChatActionAsync(long chatId, string action, CancellationToken ct = default);

    // ── Callbacks ────────────────────────────────────────────────────────────

    /// <summary>Answers a callback query raised by an inline keyboard button press.</summary>
    Task AnswerCallbackQueryAsync(
        string callbackQueryId,
        string? text = null,
        bool showAlert = false,
        string? url = null,
        int cacheTime = 0,
        CancellationToken ct = default);

    // ── Updates ──────────────────────────────────────────────────────────────

    /// <summary>
    /// Retrieves pending updates using long-polling. Pass the last received
    /// <c>update_id + 1</c> as <paramref name="offset"/> to acknowledge updates.
    /// </summary>
    Task<TelegramUpdate[]> GetUpdatesAsync(
        long? offset = null,
        int? limit = null,
        int? timeoutSeconds = null,
        string[]? allowedUpdates = null,
        CancellationToken ct = default);

    // ── Webhooks ─────────────────────────────────────────────────────────────

    /// <summary>Sets a webhook to receive updates at <paramref name="url"/>.</summary>
    Task SetWebhookAsync(string url, SetWebhookParameters? parameters = null, CancellationToken ct = default);

    /// <summary>Removes the webhook and switches back to long-polling.</summary>
    Task DeleteWebhookAsync(bool dropPendingUpdates = false, CancellationToken ct = default);

    /// <summary>Returns current webhook status.</summary>
    Task<WebhookInfo> GetWebhookInfoAsync(CancellationToken ct = default);

    // ── Files ────────────────────────────────────────────────────────────────

    /// <summary>Gets information about a file and prepares it for download.</summary>
    Task<TelegramFile> GetFileAsync(string fileId, CancellationToken ct = default);

    /// <summary>Downloads the file at <paramref name="filePath"/> (from <see cref="GetFileAsync"/>) into <paramref name="destination"/>.</summary>
    Task DownloadFileAsync(string filePath, Stream destination, CancellationToken ct = default);
}
