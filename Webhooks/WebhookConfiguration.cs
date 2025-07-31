// =============================================================================
// Author: Vladyslav Zaiets | https://sarmkadan.com
// CTO & Software Architect
// =============================================================================

using System.Text.Json.Serialization;

namespace Zaiets.TelegramBot.Lite.Webhooks;

/// <summary>Parameters for setting a Telegram webhook.</summary>
public sealed class SetWebhookParameters
{
    /// <summary>HTTPS URL to send updates to. Use an empty string to remove the webhook.</summary>
    [JsonPropertyName("url")]
    public string Url { get; set; } = string.Empty;

    /// <summary>
    /// Maximum allowed number of simultaneous HTTPS connections to the webhook.
    /// Range: 1–100. Default: 40.
    /// </summary>
    [JsonPropertyName("max_connections")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? MaxConnections { get; set; }

    /// <summary>
    /// List of the update types you want your bot to receive.
    /// Omit to receive all update types.
    /// </summary>
    [JsonPropertyName("allowed_updates")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string[]? AllowedUpdates { get; set; }

    /// <summary>A secret token sent in every webhook request as <c>X-Telegram-Bot-Api-Secret-Token</c>.</summary>
    [JsonPropertyName("secret_token")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? SecretToken { get; set; }

    /// <summary>Pass <c>true</c> to drop all pending updates.</summary>
    [JsonPropertyName("drop_pending_updates")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public bool DropPendingUpdates { get; set; }
}

/// <summary>Information about the current webhook status.</summary>
public sealed class WebhookInfo
{
    [JsonPropertyName("url")] public string Url { get; init; } = string.Empty;
    [JsonPropertyName("has_custom_certificate")] public bool HasCustomCertificate { get; init; }
    [JsonPropertyName("pending_update_count")] public int PendingUpdateCount { get; init; }
    [JsonPropertyName("ip_address")] public string? IpAddress { get; init; }
    [JsonPropertyName("last_error_date")] public long? LastErrorDate { get; init; }
    [JsonPropertyName("last_error_message")] public string? LastErrorMessage { get; init; }
    [JsonPropertyName("last_synchronization_error_date")] public long? LastSynchronizationErrorDate { get; init; }
    [JsonPropertyName("max_connections")] public int? MaxConnections { get; init; }
    [JsonPropertyName("allowed_updates")] public string[]? AllowedUpdates { get; init; }

    /// <summary>Whether a webhook URL is currently set.</summary>
    [JsonIgnore]
    public bool IsActive => !string.IsNullOrEmpty(Url);

    /// <summary>UTC time of the last webhook error, if any.</summary>
    [JsonIgnore]
    public DateTimeOffset? LastErrorAt =>
        LastErrorDate.HasValue ? DateTimeOffset.FromUnixTimeSeconds(LastErrorDate.Value) : null;
}

/// <summary>Well-known Telegram update type names for use with <see cref="SetWebhookParameters.AllowedUpdates"/>.</summary>
public static class UpdateTypes
{
    public const string Message = "message";
    public const string EditedMessage = "edited_message";
    public const string ChannelPost = "channel_post";
    public const string EditedChannelPost = "edited_channel_post";
    public const string InlineQuery = "inline_query";
    public const string ChosenInlineResult = "chosen_inline_result";
    public const string CallbackQuery = "callback_query";
    public const string ShippingQuery = "shipping_query";
    public const string PreCheckoutQuery = "pre_checkout_query";
    public const string Poll = "poll";
    public const string PollAnswer = "poll_answer";
    public const string MyChatMember = "my_chat_member";
    public const string ChatMember = "chat_member";
    public const string ChatJoinRequest = "chat_join_request";
}
