using System.Text.Json;
using DSharpPlus;
using DSharpPlus.SlashCommands;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Toaster.Commands;
using Toaster.Models;
using Toaster.Repositories;
using Toaster.Repositories.Base;
using Toaster.Services;
using Toaster.Services.Base;

namespace Toaster;

class Program
{
    static async Task Main(string[] args)
    {

        var configuration = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
            .Build();

        string token = configuration["Discord:Token"] ?? throw new InvalidOperationException("Discord token is not configured.");

        var services = new ServiceCollection();
        services.AddSingleton(new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });
        services.AddTransient<IAgentRepository, AgentPseudoRepository>();
        services.AddTransient<IAgentService, AgentService>();

        var provider = services.BuildServiceProvider();


        DiscordClient client = new(new DiscordConfiguration
        {
            Token = token,
            TokenType = TokenType.Bot,
            Intents = DiscordIntents.All
        });
        client.Ready += async (client, e) =>
        {
            await client.UpdateStatusAsync(new DSharpPlus.Entities.DiscordActivity("Toasting", DSharpPlus.Entities.ActivityType.Playing));
        };

        var slash = client.UseSlashCommands(new SlashCommandsConfiguration
        {
            Services = provider,
        });
        slash.RegisterCommands<AgentCommands>(758002334180835448);

        await client.ConnectAsync();
        await Task.Delay(-1);
    }
}