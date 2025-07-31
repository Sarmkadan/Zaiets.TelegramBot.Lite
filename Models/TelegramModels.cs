// =============================================================================
// Author: Vladyslav Zaiets | https://sarmkadan.com
// CTO & Software Architect
// =============================================================================

using System.Text.Json.Serialization;

namespace Zaiets.TelegramBot.Lite.Models;

/// <summary>Represents a Telegram user or bot.</summary>
public sealed class TelegramUser
{
    [JsonPropertyName("id")] public long Id { get; init; }
    [JsonPropertyName("is_bot")] public bool IsBot { get; init; }
    [JsonPropertyName("first_name")] public string FirstName { get; init; } = string.Empty;
    [JsonPropertyName("last_name")] public string? LastName { get; init; }
    [JsonPropertyName("username")] public string? Username { get; init; }
    [JsonPropertyName("language_code")] public string? LanguageCode { get; init; }
    [JsonPropertyName("can_join_groups")] public bool? CanJoinGroups { get; init; }
    [JsonPropertyName("can_read_all_group_messages")] public bool? CanReadAllGroupMessages { get; init; }
    [JsonPropertyName("supports_inline_queries")] public bool? SupportsInlineQueries { get; init; }

    /// <summary>Full display name combining first and last name.</summary>
    public string FullName => LastName is null ? FirstName : $"{FirstName} {LastName}";
}

/// <summary>Represents a Telegram chat (private, group, supergroup, or channel).</summary>
public sealed class TelegramChat
{
    [JsonPropertyName("id")] public long Id { get; init; }
    [JsonPropertyName("type")] public string Type { get; init; } = string.Empty;
    [JsonPropertyName("title")] public string? Title { get; init; }
    [JsonPropertyName("username")] public string? Username { get; init; }
    [JsonPropertyName("first_name")] public string? FirstName { get; init; }
    [JsonPropertyName("last_name")] public string? LastName { get; init; }
    [JsonPropertyName("description")] public string? Description { get; init; }
    [JsonPropertyName("invite_link")] public string? InviteLink { get; init; }

    public bool IsPrivate => Type == "private";
    public bool IsGroup => Type == "group";
    public bool IsSupergroup => Type == "supergroup";
    public bool IsChannel => Type == "channel";
}

/// <summary>Represents a Telegram message.</summary>
public sealed class TelegramMessage
{
    [JsonPropertyName("message_id")] public long MessageId { get; init; }
    [JsonPropertyName("from")] public TelegramUser? From { get; init; }
    [JsonPropertyName("chat")] public TelegramChat Chat { get; init; } = null!;
    [JsonPropertyName("date")] public long Date { get; init; }
    [JsonPropertyName("text")] public string? Text { get; init; }
    [JsonPropertyName("caption")] public string? Caption { get; init; }
    [JsonPropertyName("photo")] public PhotoSize[]? Photo { get; init; }
    [JsonPropertyName("document")] public TelegramDocument? Document { get; init; }
    [JsonPropertyName("reply_to_message")] public TelegramMessage? ReplyToMessage { get; init; }
    [JsonPropertyName("forward_from")] public TelegramUser? ForwardFrom { get; init; }
    [JsonPropertyName("forward_from_chat")] public TelegramChat? ForwardFromChat { get; init; }
    [JsonPropertyName("edit_date")] public long? EditDate { get; init; }

    /// <summary>UTC date/time when the message was sent.</summary>
    public DateTimeOffset SentAt => DateTimeOffset.FromUnixTimeSeconds(Date);
}

/// <summary>Represents one size of a photo or thumbnail.</summary>
public sealed class PhotoSize
{
    [JsonPropertyName("file_id")] public string FileId { get; init; } = string.Empty;
    [JsonPropertyName("file_unique_id")] public string FileUniqueId { get; init; } = string.Empty;
    [JsonPropertyName("width")] public int Width { get; init; }
    [JsonPropertyName("height")] public int Height { get; init; }
    [JsonPropertyName("file_size")] public long? FileSize { get; init; }
}

/// <summary>Represents a general file.</summary>
public sealed class TelegramDocument
{
    [JsonPropertyName("file_id")] public string FileId { get; init; } = string.Empty;
    [JsonPropertyName("file_unique_id")] public string FileUniqueId { get; init; } = string.Empty;
    [JsonPropertyName("file_name")] public string? FileName { get; init; }
    [JsonPropertyName("mime_type")] public string? MimeType { get; init; }
    [JsonPropertyName("file_size")] public long? FileSize { get; init; }
    [JsonPropertyName("thumbnail")] public PhotoSize? Thumbnail { get; init; }
}

/// <summary>Represents a file ready for download.</summary>
public sealed class TelegramFile
{
    [JsonPropertyName("file_id")] public string FileId { get; init; } = string.Empty;
    [JsonPropertyName("file_unique_id")] public string FileUniqueId { get; init; } = string.Empty;
    [JsonPropertyName("file_size")] public long? FileSize { get; init; }
    [JsonPropertyName("file_path")] public string? FilePath { get; init; }
}

/// <summary>Represents an incoming update from Telegram.</summary>
public sealed class TelegramUpdate
{
    [JsonPropertyName("update_id")] public long UpdateId { get; init; }
    [JsonPropertyName("message")] public TelegramMessage? Message { get; init; }
    [JsonPropertyName("edited_message")] public TelegramMessage? EditedMessage { get; init; }
    [JsonPropertyName("channel_post")] public TelegramMessage? ChannelPost { get; init; }
    [JsonPropertyName("callback_query")] public CallbackQuery? CallbackQuery { get; init; }
}

/// <summary>Represents an incoming callback query from an inline keyboard button.</summary>
public sealed class CallbackQuery
{
    [JsonPropertyName("id")] public string Id { get; init; } = string.Empty;
    [JsonPropertyName("from")] public TelegramUser From { get; init; } = null!;
    [JsonPropertyName("message")] public TelegramMessage? Message { get; init; }
    [JsonPropertyName("inline_message_id")] public string? InlineMessageId { get; init; }
    [JsonPropertyName("chat_instance")] public string ChatInstance { get; init; } = string.Empty;
    [JsonPropertyName("data")] public string? Data { get; init; }
}

/// <summary>Wraps a Telegram API response.</summary>
public sealed class TelegramApiResponse<T>
{
    [JsonPropertyName("ok")] public bool Ok { get; init; }
    [JsonPropertyName("result")] public T? Result { get; init; }
    [JsonPropertyName("description")] public string? Description { get; init; }
    [JsonPropertyName("error_code")] public int? ErrorCode { get; init; }
}
