// =============================================================================
// Author: Vladyslav Zaiets | https://sarmkadan.com
// CTO & Software Architect
// =============================================================================

using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Zaiets.TelegramBot.Lite.Keyboards;
using Zaiets.TelegramBot.Lite.Models;
using Zaiets.TelegramBot.Lite.Webhooks;

namespace Zaiets.TelegramBot.Lite;

/// <summary>
/// Default implementation of <see cref="ITelegramBotClient"/>.
/// Communicates with the Telegram Bot API over HTTPS.
/// </summary>
public sealed class TelegramBotClient : ITelegramBotClient
{
    private readonly HttpClient _http;
    private readonly TelegramBotOptions _options;
    private readonly ILogger<TelegramBotClient> _logger;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        Converters = { new JsonStringEnumConverter(JsonNamingPolicy.SnakeCaseLower) }
    };

    /// <param name="httpClient">Named/typed HTTP client (base address is set by the extension method).</param>
    /// <param name="options">Bot configuration.</param>
    /// <param name="logger">Optional logger.</param>
    public TelegramBotClient(
        HttpClient httpClient,
        IOptions<TelegramBotOptions> options,
        ILogger<TelegramBotClient> logger)
    {
        _options = options.Value;
        _options.Validate();
        _http = httpClient;
        _logger = logger;
    }

    // ── Bot info ─────────────────────────────────────────────────────────────

    public Task<TelegramUser> GetMeAsync(CancellationToken ct = default) =>
        CallAsync<TelegramUser>("getMe", null, ct);

    // ── Messaging ────────────────────────────────────────────────────────────

    public Task<TelegramMessage> SendMessageAsync(
        long chatId, string text,
        string? parseMode = null, object? replyMarkup = null,
        long? replyToMessageId = null, bool disableWebPagePreview = false,
        bool disableNotification = false, CancellationToken ct = default)
    {
        var payload = new Dictionary<string, object?>
        {
            ["chat_id"] = chatId,
            ["text"] = text,
            ["parse_mode"] = parseMode ?? _options.DefaultParseMode,
            ["reply_markup"] = replyMarkup,
            ["reply_to_message_id"] = replyToMessageId,
            ["disable_web_page_preview"] = disableWebPagePreview ? true : null,
            ["disable_notification"] = disableNotification ? true : null
        };
        return CallAsync<TelegramMessage>("sendMessage", payload, ct);
    }

    public Task<TelegramMessage> EditMessageTextAsync(
        long chatId, long messageId, string text,
        string? parseMode = null, object? replyMarkup = null,
        CancellationToken ct = default)
    {
        var payload = new Dictionary<string, object?>
        {
            ["chat_id"] = chatId,
            ["message_id"] = messageId,
            ["text"] = text,
            ["parse_mode"] = parseMode ?? _options.DefaultParseMode,
            ["reply_markup"] = replyMarkup
        };
        return CallAsync<TelegramMessage>("editMessageText", payload, ct);
    }

    public async Task DeleteMessageAsync(long chatId, long messageId, CancellationToken ct = default)
    {
        var payload = new Dictionary<string, object?> { ["chat_id"] = chatId, ["message_id"] = messageId };
        await CallAsync<bool>("deleteMessage", payload, ct);
    }

    public Task<TelegramMessage> ForwardMessageAsync(
        long chatId, long fromChatId, long messageId,
        bool disableNotification = false, CancellationToken ct = default)
    {
        var payload = new Dictionary<string, object?>
        {
            ["chat_id"] = chatId,
            ["from_chat_id"] = fromChatId,
            ["message_id"] = messageId,
            ["disable_notification"] = disableNotification ? true : null
        };
        return CallAsync<TelegramMessage>("forwardMessage", payload, ct);
    }

    // ── Media ────────────────────────────────────────────────────────────────

    public async Task<TelegramMessage> SendPhotoAsync(
        long chatId, Stream photo, string fileName,
        string? caption = null, string? parseMode = null,
        object? replyMarkup = null, CancellationToken ct = default)
    {
        using var form = new MultipartFormDataContent();
        form.Add(new StringContent(chatId.ToString()), "chat_id");
        form.Add(new StreamContent(photo), "photo", fileName);
        if (caption is not null) form.Add(new StringContent(caption), "caption");
        var pm = parseMode ?? _options.DefaultParseMode;
        if (pm is not null) form.Add(new StringContent(pm), "parse_mode");
        if (replyMarkup is not null)
            form.Add(new StringContent(JsonSerializer.Serialize(replyMarkup, JsonOptions)), "reply_markup");
        return await CallMultipartAsync<TelegramMessage>("sendPhoto", form, ct);
    }

    public Task<TelegramMessage> SendPhotoAsync(
        long chatId, string fileIdOrUrl,
        string? caption = null, string? parseMode = null,
        object? replyMarkup = null, CancellationToken ct = default)
    {
        var payload = new Dictionary<string, object?>
        {
            ["chat_id"] = chatId, ["photo"] = fileIdOrUrl,
            ["caption"] = caption, ["parse_mode"] = parseMode ?? _options.DefaultParseMode,
            ["reply_markup"] = replyMarkup
        };
        return CallAsync<TelegramMessage>("sendPhoto", payload, ct);
    }

    public async Task<TelegramMessage> SendDocumentAsync(
        long chatId, Stream document, string fileName,
        string? caption = null, string? parseMode = null,
        object? replyMarkup = null, CancellationToken ct = default)
    {
        using var form = new MultipartFormDataContent();
        form.Add(new StringContent(chatId.ToString()), "chat_id");
        form.Add(new StreamContent(document), "document", fileName);
        if (caption is not null) form.Add(new StringContent(caption), "caption");
        var pm = parseMode ?? _options.DefaultParseMode;
        if (pm is not null) form.Add(new StringContent(pm), "parse_mode");
        if (replyMarkup is not null)
            form.Add(new StringContent(JsonSerializer.Serialize(replyMarkup, JsonOptions)), "reply_markup");
        return await CallMultipartAsync<TelegramMessage>("sendDocument", form, ct);
    }

    public Task<TelegramMessage> SendDocumentAsync(
        long chatId, string fileIdOrUrl,
        string? caption = null, string? parseMode = null,
        object? replyMarkup = null, CancellationToken ct = default)
    {
        var payload = new Dictionary<string, object?>
        {
            ["chat_id"] = chatId, ["document"] = fileIdOrUrl,
            ["caption"] = caption, ["parse_mode"] = parseMode ?? _options.DefaultParseMode,
            ["reply_markup"] = replyMarkup
        };
        return CallAsync<TelegramMessage>("sendDocument", payload, ct);
    }

    // ── Chat actions ─────────────────────────────────────────────────────────

    public async Task SendChatActionAsync(long chatId, string action, CancellationToken ct = default)
    {
        var payload = new Dictionary<string, object?> { ["chat_id"] = chatId, ["action"] = action };
        await CallAsync<bool>("sendChatAction", payload, ct);
    }

    // ── Callbacks ────────────────────────────────────────────────────────────

    public async Task AnswerCallbackQueryAsync(
        string callbackQueryId, string? text = null, bool showAlert = false,
        string? url = null, int cacheTime = 0, CancellationToken ct = default)
    {
        var payload = new Dictionary<string, object?>
        {
            ["callback_query_id"] = callbackQueryId,
            ["text"] = text,
            ["show_alert"] = showAlert ? true : null,
            ["url"] = url,
            ["cache_time"] = cacheTime > 0 ? cacheTime : null
        };
        await CallAsync<bool>("answerCallbackQuery", payload, ct);
    }

    // ── Updates ──────────────────────────────────────────────────────────────

    public Task<TelegramUpdate[]> GetUpdatesAsync(
        long? offset = null, int? limit = null,
        int? timeoutSeconds = null, string[]? allowedUpdates = null,
        CancellationToken ct = default)
    {
        var payload = new Dictionary<string, object?>
        {
            ["offset"] = offset,
            ["limit"] = limit,
            ["timeout"] = timeoutSeconds,
            ["allowed_updates"] = allowedUpdates
        };
        return CallAsync<TelegramUpdate[]>("getUpdates", payload, ct);
    }

    // ── Webhooks ─────────────────────────────────────────────────────────────

    public async Task SetWebhookAsync(string url, SetWebhookParameters? parameters = null, CancellationToken ct = default)
    {
        var p = parameters ?? new SetWebhookParameters();
        p.Url = url;
        await CallAsync<bool>("setWebhook", ToDictionary(p), ct);
    }

    public async Task DeleteWebhookAsync(bool dropPendingUpdates = false, CancellationToken ct = default)
    {
        var payload = new Dictionary<string, object?>
        {
            ["drop_pending_updates"] = dropPendingUpdates ? true : null
        };
        await CallAsync<bool>("deleteWebhook", payload, ct);
    }

    public Task<WebhookInfo> GetWebhookInfoAsync(CancellationToken ct = default) =>
        CallAsync<WebhookInfo>("getWebhookInfo", null, ct);

    // ── Files ────────────────────────────────────────────────────────────────

    public Task<TelegramFile> GetFileAsync(string fileId, CancellationToken ct = default) =>
        CallAsync<TelegramFile>("getFile", new Dictionary<string, object?> { ["file_id"] = fileId }, ct);

    public async Task DownloadFileAsync(string filePath, Stream destination, CancellationToken ct = default)
    {
        var downloadUrl = $"{_options.BaseUrl}/file/bot{_options.Token}/{filePath}";
        using var response = await _http.GetAsync(downloadUrl, HttpCompletionOption.ResponseHeadersRead, ct);
        response.EnsureSuccessStatusCode();
        await response.Content.CopyToAsync(destination, ct);
    }

    // ── Internal helpers ─────────────────────────────────────────────────────

    private async Task<T> CallAsync<T>(
        string method, Dictionary<string, object?>? payload, CancellationToken ct)
    {
        var url = $"bot{_options.Token}/{method}";
        _logger.LogDebug("Telegram → {Method}", method);

        HttpResponseMessage response;
        if (payload is null || payload.Count == 0)
        {
            response = await _http.GetAsync(url, ct);
        }
        else
        {
            var filtered = FilterNulls(payload);
            response = await _http.PostAsJsonAsync(url, filtered, JsonOptions, ct);
        }

        return await ReadResponseAsync<T>(method, response, ct);
    }

    private async Task<T> CallMultipartAsync<T>(
        string method, MultipartFormDataContent form, CancellationToken ct)
    {
        var url = $"bot{_options.Token}/{method}";
        _logger.LogDebug("Telegram multipart → {Method}", method);
        var response = await _http.PostAsync(url, form, ct);
        return await ReadResponseAsync<T>(method, response, ct);
    }

    private static async Task<T> ReadResponseAsync<T>(
        string method, HttpResponseMessage response, CancellationToken ct)
    {
        var apiResponse = await response.Content.ReadFromJsonAsync<TelegramApiResponse<T>>(JsonOptions, ct)
                          ?? throw new TelegramBotException($"Empty response from Telegram for method '{method}'.");

        if (!apiResponse.Ok)
            throw new TelegramBotException(
                apiResponse.Description ?? "Unknown Telegram API error.",
                apiResponse.ErrorCode);

        return apiResponse.Result!;
    }

    private static Dictionary<string, object> FilterNulls(Dictionary<string, object?> input) =>
        input.Where(kv => kv.Value is not null)
             .ToDictionary(kv => kv.Key, kv => kv.Value!);

    private static Dictionary<string, object?> ToDictionary<T>(T obj)
    {
        var json = JsonSerializer.Serialize(obj, JsonOptions);
        return JsonSerializer.Deserialize<Dictionary<string, object?>>(json, JsonOptions)!;
    }
}
