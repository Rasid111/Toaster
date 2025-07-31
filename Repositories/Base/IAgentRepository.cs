using Toaster.Models;

namespace Toaster.Repositories.Base
{
    public interface IAgentRepository
    {
        public Task<Agent> GetRandomAgentAsync();
        public Task<Agent> GetRandomDuelistAsync();
        public Task<Agent> GetRandomControllerAsync();
        public Task<Agent> GetRandomInitiatorAsync();
        public Task<Agent> GetRandomSentinelAsync();
    }
}