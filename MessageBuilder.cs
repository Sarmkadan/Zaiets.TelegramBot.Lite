// =============================================================================
// Author: Vladyslav Zaiets | https://sarmkadan.com
// CTO & Software Architect
// =============================================================================

using System.Text;

namespace Zaiets.TelegramBot.Lite;

/// <summary>
/// Fluent builder for Telegram HTML-formatted message text.
/// Handles all necessary HTML escaping automatically.
/// </summary>
/// <example>
/// <code>
/// var text = MessageBuilder.Create()
///     .Bold("Hello, World!")
///     .NewLine()
///     .Text("Current time: ")
///     .Code(DateTime.UtcNow.ToString("O"))
///     .NewLine(2)
///     .Link("Visit site", "https://sarmkadan.com")
///     .Build();
/// </code>
/// </example>
public sealed class MessageBuilder
{
    private readonly StringBuilder _sb = new();

    private MessageBuilder() { }

    /// <summary>Creates a new <see cref="MessageBuilder"/> instance.</summary>
    public static MessageBuilder Create() => new();

    /// <summary>Appends plain (escaped) text.</summary>
    public MessageBuilder Text(string text)
    {
        _sb.Append(Escape(text));
        return this;
    }

    /// <summary>Appends text wrapped in HTML <c>&lt;b&gt;</c> tags.</summary>
    public MessageBuilder Bold(string text)
    {
        _sb.Append("<b>").Append(Escape(text)).Append("</b>");
        return this;
    }

    /// <summary>Appends text wrapped in HTML <c>&lt;i&gt;</c> tags.</summary>
    public MessageBuilder Italic(string text)
    {
        _sb.Append("<i>").Append(Escape(text)).Append("</i>");
        return this;
    }

    /// <summary>Appends text wrapped in HTML <c>&lt;u&gt;</c> tags.</summary>
    public MessageBuilder Underline(string text)
    {
        _sb.Append("<u>").Append(Escape(text)).Append("</u>");
        return this;
    }

    /// <summary>Appends text wrapped in HTML <c>&lt;s&gt;</c> (strikethrough) tags.</summary>
    public MessageBuilder Strikethrough(string text)
    {
        _sb.Append("<s>").Append(Escape(text)).Append("</s>");
        return this;
    }

    /// <summary>Appends inline <c>&lt;code&gt;</c> text.</summary>
    public MessageBuilder Code(string text)
    {
        _sb.Append("<code>").Append(Escape(text)).Append("</code>");
        return this;
    }

    /// <summary>Appends a multi-line <c>&lt;pre&gt;</c> code block with an optional language hint.</summary>
    public MessageBuilder CodeBlock(string code, string? language = null)
    {
        if (language is not null)
            _sb.Append("<pre><code class=\"language-").Append(Escape(language)).Append("\">")
               .Append(Escape(code)).Append("</code></pre>");
        else
            _sb.Append("<pre>").Append(Escape(code)).Append("</pre>");
        return this;
    }

    /// <summary>Appends a spoiler-hidden text block.</summary>
    public MessageBuilder Spoiler(string text)
    {
        _sb.Append("<tg-spoiler>").Append(Escape(text)).Append("</tg-spoiler>");
        return this;
    }

    /// <summary>Appends a hyperlink.</summary>
    public MessageBuilder Link(string label, string url)
    {
        _sb.Append("<a href=\"").Append(url).Append("\">").Append(Escape(label)).Append("</a>");
        return this;
    }

    /// <summary>Appends a mention link for a user by their numeric ID.</summary>
    public MessageBuilder MentionUser(string displayName, long userId)
    {
        _sb.Append("<a href=\"tg://user?id=").Append(userId).Append("\">")
           .Append(Escape(displayName)).Append("</a>");
        return this;
    }

    /// <summary>Appends one (default) or more newline characters.</summary>
    public MessageBuilder NewLine(int count = 1)
    {
        for (var i = 0; i < count; i++) _sb.Append('\n');
        return this;
    }

    /// <summary>Appends a horizontal-rule-like separator (em-dashes).</summary>
    public MessageBuilder Divider(int length = 20)
    {
        _sb.Append(new string('—', length));
        return this;
    }

    /// <summary>Returns the fully built HTML string.</summary>
    public string Build() => _sb.ToString();

    /// <inheritdoc cref="Build"/>
    public override string ToString() => Build();

    /// <summary>Escapes characters that have special meaning in Telegram HTML mode.</summary>
    public static string Escape(string text) =>
        text.Replace("&", "&amp;")
            .Replace("<", "&lt;")
            .Replace(">", "&gt;")
            .Replace("\"", "&quot;");
}
