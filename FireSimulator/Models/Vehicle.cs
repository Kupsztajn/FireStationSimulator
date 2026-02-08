using FireSimulator.Core;
using FireSimulator.Patterns.State;

namespace FireSimulator.Models
{
    public class Vehicle
    {
        public int Id { get; }
        public VehicleState State { get; set; }
        public FireStation HomeStation { get; }
        public Coordinates CurrentLocation { get; set; }
        public Incident AssignedIncident { get; set; }

        public Vehicle(int id, FireStation homeStation)
        {
            Id = id;
            HomeStation = homeStation;
            State = VehicleState.Available;
            CurrentLocation = homeStation.Location;
        }
    }
}