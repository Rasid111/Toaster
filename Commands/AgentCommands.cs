using DSharpPlus.SlashCommands;
using DSharpPlus.Entities;
using DSharpPlus;
using Toaster.Services.Base;
using Toaster.Services;

namespace Toaster.Commands;

public class AgentCommands(IAgentService agentService) : ApplicationCommandModule
{
    readonly IAgentService _agentService = agentService;

    [SlashCommand("ragent", "Get a random agent")]
    public async Task GetRandomAgent(InteractionContext ctx)
    {
        var agentTask = _agentService.GetRandomAgentAsync();
        await ctx.CreateResponseAsync(InteractionResponseType.ChannelMessageWithSource,
            new DiscordInteractionResponseBuilder().WithContent($"Your should play {(await agentTask).Name}"));
    }
}
