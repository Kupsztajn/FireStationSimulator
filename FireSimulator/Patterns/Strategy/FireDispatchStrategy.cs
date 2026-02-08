using FireSimulator.Models;

namespace FireSimulator.Patterns.Strategy
{
    public class FireDispatchStrategy : IDispatchStrategy
    {
        public int GetRequiredVehicles(IncidentType type)
        {
            return type == IncidentType.PZ ? 3 : 2;
        }
    }
}