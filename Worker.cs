using System.Net.NetworkInformation;
using Discord;
using Discord.WebSocket;

namespace just_discord_bot;

public class Worker(
    ILogger<Worker> logger,
    IConfiguration configuration,
    DiscordSocketConfig socketConfig) : BackgroundService
{
    private DiscordSocketClient client = new(socketConfig);
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        client.Log += OnLogAsync;

        var token = configuration["DISCORD_TOKEN"] ?? throw new InvalidOperationException("DISCORD_TOKEN が設定されていません。");
        
        try
        {
            await client.LoginAsync(TokenType.Bot, token);
            await client.StartAsync();

            await Task.Delay(Timeout.Infinite, stoppingToken);
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested){}
        finally
        {
            await client.StopAsync();
        }
    }
    private Task OnLogAsync(LogMessage message)
    {
        var severity = message.Severity switch
        {
            LogSeverity.Critical => LogLevel.Critical,
            LogSeverity.Error => LogLevel.Error,
            LogSeverity.Warning => LogLevel.Warning,
            LogSeverity.Info => LogLevel.Information,
            LogSeverity.Verbose => LogLevel.Debug,
            LogSeverity.Debug => LogLevel.Trace,
            _ => LogLevel.Information
        };
        
        logger.Log(severity, message.Exception, "[{Source}]{Message}", message.Source, message.Message);

        return Task.CompletedTask;
    }
}
