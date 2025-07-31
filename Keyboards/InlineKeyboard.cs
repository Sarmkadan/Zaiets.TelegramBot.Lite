// =============================================================================
// Author: Vladyslav Zaiets | https://sarmkadan.com
// CTO & Software Architect
// =============================================================================

using System.Text.Json.Serialization;

namespace Zaiets.TelegramBot.Lite.Keyboards;

/// <summary>Fluent builder for Telegram inline keyboards.</summary>
/// <example>
/// <code>
/// var keyboard = InlineKeyboard.Create()
///     .AddRow()
///         .AddButton("Visit Site", url: "https://example.com")
///         .AddButton("Help", callbackData: "cmd:help")
///     .AddRow()
///         .AddButton("Cancel", callbackData: "cmd:cancel")
///     .Build();
/// </code>
/// </example>
public sealed class InlineKeyboard
{
    private readonly List<List<InlineKeyboardButton>> _rows = [];
    private List<InlineKeyboardButton>? _currentRow;

    private InlineKeyboard() { }

    /// <summary>Creates a new <see cref="InlineKeyboard"/> builder.</summary>
    public static InlineKeyboard Create() => new();

    /// <summary>Starts a new button row. Subsequent <see cref="AddButton"/> calls append to this row.</summary>
    public InlineKeyboard AddRow()
    {
        _currentRow = [];
        _rows.Add(_currentRow);
        return this;
    }

    /// <summary>Adds a callback-data button to the current row.</summary>
    public InlineKeyboard AddButton(string text, string callbackData)
    {
        EnsureRow();
        _currentRow!.Add(new InlineKeyboardButton { Text = text, CallbackData = callbackData });
        return this;
    }

    /// <summary>Adds a URL button to the current row.</summary>
    public InlineKeyboard AddUrlButton(string text, string url)
    {
        EnsureRow();
        _currentRow!.Add(new InlineKeyboardButton { Text = text, Url = url });
        return this;
    }

    /// <summary>Adds a button that opens a web app.</summary>
    public InlineKeyboard AddWebAppButton(string text, string webAppUrl)
    {
        EnsureRow();
        _currentRow!.Add(new InlineKeyboardButton { Text = text, WebApp = new WebAppInfo { Url = webAppUrl } });
        return this;
    }

    /// <summary>Adds a switch-to-inline-query button.</summary>
    public InlineKeyboard AddSwitchInlineButton(string text, string query = "")
    {
        EnsureRow();
        _currentRow!.Add(new InlineKeyboardButton { Text = text, SwitchInlineQuery = query });
        return this;
    }

    /// <summary>Finalizes the builder and returns the markup object ready to send.</summary>
    public InlineKeyboardMarkup Build()
    {
        if (_rows.Count == 0)
            throw new InvalidOperationException("Inline keyboard must have at least one row with one button.");
        return new InlineKeyboardMarkup { InlineKeyboard = _rows.Select(r => r.ToArray()).ToArray() };
    }

    private void EnsureRow()
    {
        if (_currentRow is null)
            AddRow();
    }
}

/// <summary>Serializable inline keyboard markup sent to the Telegram API.</summary>
public sealed class InlineKeyboardMarkup
{
    [JsonPropertyName("inline_keyboard")]
    public InlineKeyboardButton[][] InlineKeyboard { get; init; } = [];
}

/// <summary>Represents a single inline keyboard button.</summary>
public sealed class InlineKeyboardButton
{
    [JsonPropertyName("text")] public string Text { get; init; } = string.Empty;
    [JsonPropertyName("callback_data")] [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? CallbackData { get; init; }
    [JsonPropertyName("url")] [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Url { get; init; }
    [JsonPropertyName("web_app")] [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public WebAppInfo? WebApp { get; init; }
    [JsonPropertyName("switch_inline_query")] [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? SwitchInlineQuery { get; init; }
}

/// <summary>Describes a web app launched from a button.</summary>
public sealed class WebAppInfo
{
    [JsonPropertyName("url")] public string Url { get; init; } = string.Empty;
}
