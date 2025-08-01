using DSharpPlus.SlashCommands;
using DSharpPlus.Entities;
using DSharpPlus;
using Toaster.Services.Base;
using Toaster.Services;

namespace Toaster.Commands;

public class AgentCommands(IAgentService agentService) : ApplicationCommandModule
{
    readonly IAgentService _agentService = agentService;

    [SlashCommand("help", "What Toaster can do for you?")]
    public static async Task Help(InteractionContext ctx)
    {
        await ctx.CreateResponseAsync(InteractionResponseType.ChannelMessageWithSource,
            new DiscordInteractionResponseBuilder().WithContent("Toaster can help you with the following commands:\n" +
            "`/ragent` - Get a random agent\n" +
            "`/rcontroller` - Get a random controller agent\n" +
            "`/rduelist` - Get a random duelist agent\n" +
            "`/rinitiator` - Get a random initiator agent\n" +
            "`/rsentinel` - Get a random sentinel agent")
        );
    }

    [SlashCommand("ragent", "Get a random agent")]
    public async Task GetRandomAgent(InteractionContext ctx)
    {
        var agentTask = _agentService.GetRandomAgentAsync();
        await ctx.CreateResponseAsync(InteractionResponseType.ChannelMessageWithSource,
            new DiscordInteractionResponseBuilder().WithContent($"Your should play **{(await agentTask).Name}**"));
    }
    [SlashCommand("rcontroller", "Get a random controller agent")]
    public async Task GetRandomController(InteractionContext ctx)
    {
        var agentTask = _agentService.GetRandomControllerAsync();
        await ctx.CreateResponseAsync(InteractionResponseType.ChannelMessageWithSource,
            new DiscordInteractionResponseBuilder().WithContent($"Your should play **{(await agentTask).Name}**"));
    }
    [SlashCommand("rduelist", "Get a random duelist agent")]
    public async Task GetRandomDuelist(InteractionContext ctx)
    {
        var agentTask = _agentService.GetRandomDuelistAsync();
        await ctx.CreateResponseAsync(InteractionResponseType.ChannelMessageWithSource,
            new DiscordInteractionResponseBuilder().WithContent($"Your should play **{(await agentTask).Name}**"));
    }
    [SlashCommand("rinitiator", "Get a random initiator agent")]
    public async Task GetRandomInitiator(InteractionContext ctx)
    {
        var agentTask = _agentService.GetRandomControllerAsync();
        await ctx.CreateResponseAsync(InteractionResponseType.ChannelMessageWithSource,
            new DiscordInteractionResponseBuilder().WithContent($"Your should play **{(await agentTask).Name}**"));
    }
    [SlashCommand("rsentinel", "Get a random sentinel agent")]
    public async Task GetRandomSentinel(InteractionContext ctx)
    {
        var agentTask = _agentService.GetRandomSentinelAsync();
        await ctx.CreateResponseAsync(InteractionResponseType.ChannelMessageWithSource,
            new DiscordInteractionResponseBuilder().WithContent($"Your should play *{(await agentTask).Name}*"));
    }
}
