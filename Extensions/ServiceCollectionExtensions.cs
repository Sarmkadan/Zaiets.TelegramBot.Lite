// =============================================================================
// Author: Vladyslav Zaiets | https://sarmkadan.com
// CTO & Software Architect
// =============================================================================

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace Zaiets.TelegramBot.Lite.Extensions;

/// <summary>Dependency injection helpers for <c>Zaiets.TelegramBot.Lite</c>.</summary>
public static class ServiceCollectionExtensions
{
    private const string HttpClientName = "TelegramBotLite";

    /// <summary>
    /// Registers <see cref="ITelegramBotClient"/> and its dependencies using the supplied token.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <param name="token">Telegram Bot API token from @BotFather.</param>
    /// <returns>The same <see cref="IServiceCollection"/> for chaining.</returns>
    /// <example>
    /// <code>
    /// builder.Services.AddTelegramBotClient("YOUR_BOT_TOKEN");
    /// </code>
    /// </example>
    public static IServiceCollection AddTelegramBotClient(
        this IServiceCollection services, string token)
    {
        return services.AddTelegramBotClient(opt => opt.Token = token);
    }

    /// <summary>
    /// Registers <see cref="ITelegramBotClient"/> and its dependencies with full option configuration.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <param name="configure">Delegate to configure <see cref="TelegramBotOptions"/>.</param>
    /// <returns>The same <see cref="IServiceCollection"/> for chaining.</returns>
    /// <example>
    /// <code>
    /// builder.Services.AddTelegramBotClient(opt =>
    /// {
    ///     opt.Token = configuration["Telegram:Token"]!;
    ///     opt.DefaultParseMode = "HTML";
    ///     opt.HttpTimeout = TimeSpan.FromSeconds(60);
    /// });
    /// </code>
    /// </example>
    public static IServiceCollection AddTelegramBotClient(
        this IServiceCollection services, Action<TelegramBotOptions> configure)
    {
        services.Configure(configure);

        services.AddHttpClient<ITelegramBotClient, TelegramBotClient>(HttpClientName,
            (sp, client) =>
            {
                var opts = sp.GetRequiredService<IOptions<TelegramBotOptions>>().Value;
                client.BaseAddress = new Uri(opts.BaseUrl.TrimEnd('/') + '/');
                client.Timeout = opts.HttpTimeout + TimeSpan.FromSeconds(5); // headroom above API timeout
            });

        return services;
    }

    /// <summary>
    /// Registers <see cref="ITelegramBotClient"/> reading configuration from <c>IConfiguration</c>
    /// under the key <c>"Telegram"</c> (or a custom section name).
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <param name="configSectionName">Configuration section name. Default: <c>"Telegram"</c>.</param>
    /// <returns>The same <see cref="IServiceCollection"/> for chaining.</returns>
    /// <example>
    /// <code>
    /// // appsettings.json:
    /// // { "Telegram": { "Token": "123:ABC", "DefaultParseMode": "HTML" } }
    ///
    /// builder.Services.AddTelegramBotClientFromConfiguration();
    /// </code>
    /// </example>
    public static IServiceCollection AddTelegramBotClientFromConfiguration(
        this IServiceCollection services, string configSectionName = "Telegram")
    {
        // Bind from IConfiguration using the named section
        services.AddOptions<TelegramBotOptions>()
                .BindConfiguration(configSectionName)
                .ValidateOnStart();

        services.AddHttpClient<ITelegramBotClient, TelegramBotClient>(HttpClientName,
            (sp, client) =>
            {
                var opts = sp.GetRequiredService<IOptions<TelegramBotOptions>>().Value;
                client.BaseAddress = new Uri(opts.BaseUrl.TrimEnd('/') + '/');
                client.Timeout = opts.HttpTimeout + TimeSpan.FromSeconds(5);
            });

        return services;
    }
}
