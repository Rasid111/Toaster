using Toaster.Models;
using Toaster.Repositories.Base;
using Toaster.Services.Base;

namespace Toaster.Services;

public class AgentService(IAgentRepository agentRepository) : IAgentService
{
    readonly IAgentRepository _agentRepository = agentRepository;

    public async Task<Agent> GetRandomAgentAsync()
    {
        return await _agentRepository.GetRandomAgentAsync();
    }

    public async Task<Agent> GetRandomControllerAsync()
    {
        return await _agentRepository.GetRandomControllerAsync();
    }

    public async Task<Agent> GetRandomDuelistAsync()
    {
        return await _agentRepository.GetRandomDuelistAsync();
    }

    public async Task<Agent> GetRandomInitiatorAsync()
    {
        return await _agentRepository.GetRandomInitiatorAsync();
    }

    public async Task<Agent> GetRandomSentinelAsync()
    {
        return await _agentRepository.GetRandomSentinelAsync();
    }
}