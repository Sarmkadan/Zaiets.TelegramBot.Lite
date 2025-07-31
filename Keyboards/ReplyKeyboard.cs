// =============================================================================
// Author: Vladyslav Zaiets | https://sarmkadan.com
// CTO & Software Architect
// =============================================================================

using System.Text.Json.Serialization;

namespace Zaiets.TelegramBot.Lite.Keyboards;

/// <summary>Fluent builder for Telegram reply keyboards (shown below the message input).</summary>
/// <example>
/// <code>
/// var keyboard = ReplyKeyboard.Create()
///     .AddRow("Menu", "Help")
///     .AddRow("Contact", "Settings")
///     .ResizeKeyboard()
///     .Build();
/// </code>
/// </example>
public sealed class ReplyKeyboard
{
    private readonly List<List<KeyboardButton>> _rows = [];
    private bool _resizeKeyboard;
    private bool _oneTimeKeyboard;
    private bool _persistent;
    private string? _inputFieldPlaceholder;

    private ReplyKeyboard() { }

    /// <summary>Creates a new <see cref="ReplyKeyboard"/> builder.</summary>
    public static ReplyKeyboard Create() => new();

    /// <summary>Adds a row with one or more text buttons.</summary>
    public ReplyKeyboard AddRow(params string[] buttonLabels)
    {
        var row = buttonLabels.Select(label => new KeyboardButton { Text = label }).ToList();
        _rows.Add(row);
        return this;
    }

    /// <summary>Adds a row with a single request-contact button.</summary>
    public ReplyKeyboard AddContactRequestButton(string text)
    {
        _rows.Add([new KeyboardButton { Text = text, RequestContact = true }]);
        return this;
    }

    /// <summary>Adds a row with a single request-location button.</summary>
    public ReplyKeyboard AddLocationRequestButton(string text)
    {
        _rows.Add([new KeyboardButton { Text = text, RequestLocation = true }]);
        return this;
    }

    /// <summary>Requests the client to resize the keyboard vertically to fit its buttons.</summary>
    public ReplyKeyboard ResizeKeyboard()
    {
        _resizeKeyboard = true;
        return this;
    }

    /// <summary>Hides the keyboard after the user presses any button.</summary>
    public ReplyKeyboard OneTime()
    {
        _oneTimeKeyboard = true;
        return this;
    }

    /// <summary>Keeps the keyboard visible even when the text input is not focused.</summary>
    public ReplyKeyboard Persistent()
    {
        _persistent = true;
        return this;
    }

    /// <summary>Sets the placeholder text shown in the input field while the keyboard is active.</summary>
    public ReplyKeyboard WithPlaceholder(string placeholder)
    {
        _inputFieldPlaceholder = placeholder;
        return this;
    }

    /// <summary>Builds the <see cref="ReplyKeyboardMarkup"/> ready to be sent.</summary>
    public ReplyKeyboardMarkup Build()
    {
        if (_rows.Count == 0)
            throw new InvalidOperationException("Reply keyboard must have at least one row.");
        return new ReplyKeyboardMarkup
        {
            Keyboard = _rows.Select(r => r.ToArray()).ToArray(),
            ResizeKeyboard = _resizeKeyboard,
            OneTimeKeyboard = _oneTimeKeyboard,
            IsPersistent = _persistent,
            InputFieldPlaceholder = _inputFieldPlaceholder
        };
    }
}

/// <summary>Builds a <see cref="ReplyKeyboardRemove"/> to dismiss the reply keyboard.</summary>
public static class ReplyKeyboardRemoveMarkup
{
    /// <summary>Returns a markup that removes the custom keyboard from the client.</summary>
    public static ReplyKeyboardRemove Create(bool selective = false) =>
        new() { RemoveKeyboard = true, Selective = selective };
}

/// <summary>Serializable reply keyboard markup sent to the Telegram API.</summary>
public sealed class ReplyKeyboardMarkup
{
    [JsonPropertyName("keyboard")] public KeyboardButton[][] Keyboard { get; init; } = [];
    [JsonPropertyName("resize_keyboard")] public bool ResizeKeyboard { get; init; }
    [JsonPropertyName("one_time_keyboard")] public bool OneTimeKeyboard { get; init; }
    [JsonPropertyName("is_persistent")] public bool IsPersistent { get; init; }
    [JsonPropertyName("input_field_placeholder")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? InputFieldPlaceholder { get; init; }
}

/// <summary>Requests removal of the current reply keyboard.</summary>
public sealed class ReplyKeyboardRemove
{
    [JsonPropertyName("remove_keyboard")] public bool RemoveKeyboard { get; init; }
    [JsonPropertyName("selective")] public bool Selective { get; init; }
}

/// <summary>Represents a single reply keyboard button.</summary>
public sealed class KeyboardButton
{
    [JsonPropertyName("text")] public string Text { get; init; } = string.Empty;
    [JsonPropertyName("request_contact")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public bool RequestContact { get; init; }
    [JsonPropertyName("request_location")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public bool RequestLocation { get; init; }
}
