using FireSimulator.Models;

namespace FireSimulator.Patterns.Strategy
{
    public interface IDispatchStrategy
    {
        int GetRequiredVehicles(IncidentType type);
    }
}