using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FireSimulator.Models;
using FireSimulator.Patterns.Observer;
using FireSimulator.Patterns.State;

namespace FireSimulator.Core
{
    public class FireStation : IObserver
    {
        public string Name { get; }
        public Coordinates Location { get; }
        private List<Vehicle> _vehicles;
        private Random _random = new Random();
        public event EventHandler StatusChanged;

        public FireStation(string name, Coordinates location, int vehicleCount = 5)
        {
            Name = name;
            Location = location;
            _vehicles = new List<Vehicle>();
            
            for (int i = 0; i < vehicleCount; i++)
            {
                _vehicles.Add(new Vehicle(i + 1, this));
            }
        }

        public int AvailableVehiclesCount => _vehicles.Count(v => v.State == VehicleState.Available);
        public List<Vehicle> AllVehicles => _vehicles;

        public List<Vehicle> GetAvailableVehicles(int count)
        {
            return _vehicles.Where(v => v.State == VehicleState.Available).Take(count).ToList();
        }

        public void Update(Incident incident)
        {
            // Obserwator otrzymuje powiadomienie
        }

        public async Task DispatchVehicles(Incident incident, int vehiclesNeeded)
        {
            var available = GetAvailableVehicles(vehiclesNeeded);
            
            if (available.Count == 0)
                return;

            foreach (var vehicle in available)
            {
                vehicle.State = VehicleState.Busy;
                vehicle.AssignedIncident = incident;
                _ = HandleVehicleDispatch(vehicle, incident);
            }
            
            StatusChanged?.Invoke(this, EventArgs.Empty);
        }

        private async Task HandleVehicleDispatch(Vehicle vehicle, Incident incident)
        {
            await AnimateVehicleMovement(vehicle, incident.Location);
            
            bool isFalseAlarm = _random.Next(100) < 5;
            
            if (isFalseAlarm)
            {
                incident.IsFalseAlarm = true;
                await Task.Delay(_random.Next(1000, 3000));
            }
            else
            {
                await Task.Delay(_random.Next(5000, 25000));
            }
            
            await AnimateVehicleMovement(vehicle, Location);
            
            vehicle.State = VehicleState.Available;
            vehicle.AssignedIncident = null;
            vehicle.CurrentLocation = Location;
            
            StatusChanged?.Invoke(this, EventArgs.Empty);
        }

        private async Task AnimateVehicleMovement(Vehicle vehicle, Coordinates destination)
        {
            int steps = 30;
            var startLat = vehicle.CurrentLocation.Latitude;
            var startLon = vehicle.CurrentLocation.Longitude;
            var deltaLat = (destination.Latitude - startLat) / steps;
            var deltaLon = (destination.Longitude - startLon) / steps;

            for (int i = 0; i <= steps; i++)
            {
                vehicle.CurrentLocation = new Coordinates(
                    startLat + deltaLat * i,
                    startLon + deltaLon * i
                );
                StatusChanged?.Invoke(this, EventArgs.Empty);
                await Task.Delay(100);
            }
        }
    }
}