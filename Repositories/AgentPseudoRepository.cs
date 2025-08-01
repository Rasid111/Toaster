using System.Text;
using System.Text.Json;
using Toaster.Models;
using Toaster.Repositories.Base;

namespace Toaster.Repositories
{
    public class AgentPseudoRepository(JsonSerializerOptions jsonOptions) : IAgentRepository
    {
        readonly JsonSerializerOptions _jsonOptions = jsonOptions;
        public Task<Agent> GetRandomAgentAsync()
        {
            string agentsJson = File.ReadAllText("agents.json");
            var agents = System.Text.Json.JsonSerializer.Deserialize<List<Agent>>(agentsJson, _jsonOptions);
            Agent result = agents?.OrderBy(a => Guid.NewGuid()).FirstOrDefault() ?? throw new InvalidOperationException("No agents found in agents.json");
            return Task.FromResult(result);
        }

        public Task<Agent> GetRandomControllerAsync()
        {
            string agentsJson = File.ReadAllText("agents.json");
            var agents = System.Text.Json.JsonSerializer.Deserialize<List<Agent>>(agentsJson, _jsonOptions);
            Agent result = agents?.Where(a => a.Role == "Controller").OrderBy(a => Guid.NewGuid()).FirstOrDefault() ?? throw new InvalidOperationException("No agents found in agents.json");
            return Task.FromResult(result);
        }

        public Task<Agent> GetRandomDuelistAsync()
        {
            string agentsJson = File.ReadAllText("agents.json");
            var agents = System.Text.Json.JsonSerializer.Deserialize<List<Agent>>(agentsJson, _jsonOptions);
            Agent result = agents?.Where(a => a.Role == "Duelist").OrderBy(a => Guid.NewGuid()).FirstOrDefault() ?? throw new InvalidOperationException("No agents found in agents.json");
            return Task.FromResult(result);
        }

        public Task<Agent> GetRandomInitiatorAsync()
        {
            string agentsJson = File.ReadAllText("agents.json");
            var agents = System.Text.Json.JsonSerializer.Deserialize<List<Agent>>(agentsJson, _jsonOptions);
            Agent result = agents?.Where(a => a.Role == "Initiator").OrderBy(a => Guid.NewGuid()).FirstOrDefault() ?? throw new InvalidOperationException("No agents found in agents.json");
            return Task.FromResult(result);
        }

        public Task<Agent> GetRandomSentinelAsync()
        {
            string agentsJson = File.ReadAllText("agents.json");
            var agents = System.Text.Json.JsonSerializer.Deserialize<List<Agent>>(agentsJson, _jsonOptions);
            Agent result = agents?.Where(a => a.Role == "Sentinel").OrderBy(a => Guid.NewGuid()).FirstOrDefault() ?? throw new InvalidOperationException("No agents found in agents.json");
            return Task.FromResult(result);
        }
    }
}