using Toaster.Models;

namespace Toaster.Services.Base
{
    public interface IAgentService
    {
        public Task<Agent> GetRandomAgentAsync();
        public Task<Agent> GetRandomDuelistAsync();
        public Task<Agent> GetRandomControllerAsync();
        public Task<Agent> GetRandomInitiatorAsync();
        public Task<Agent> GetRandomSentinelAsync();
    }
}