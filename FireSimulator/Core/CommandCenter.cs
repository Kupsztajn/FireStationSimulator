using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
using System.Threading.Tasks;
using FireSimulator.Models;
using FireSimulator.Patterns.Observer;
using FireSimulator.Patterns.Strategy;
using FireSimulator.Utils;

namespace FireSimulator.Core
{
    public class CommandCenter : ObservedSubject
    {
        private FireStationCollection _stations;
        private IDispatchStrategy _strategy;
        private Random _random = new Random();
        private int _incidentCounter = 0;
        
        public List<Incident> ActiveIncidents { get; } = new List<Incident>();
        public event EventHandler IncidentOccurred;
        public event EventHandler StatsUpdated;

        public int TotalIncidents { get; private set; }
        public int FireIncidents { get; private set; }
        public int LocalThreats { get; private set; }
        public int FalseAlarms { get; private set; }

        public CommandCenter(FireStationCollection stations, IDispatchStrategy strategy)
        {
            _stations = stations;
            _strategy = strategy;
            
            var iterator = _stations.CreateIterator();
            while (iterator.HasNext())
            {
                AddObserver(iterator.Next());
            }
        }

        public FireStationCollection GetStations() => _stations;

        public Incident GenerateRandomIncident()
        {
            IncidentType type = _random.Next(100) < 70 ? IncidentType.MZ : IncidentType.PZ;
            
            double lat = Constants.MIN_LAT + (_random.NextDouble() * (Constants.MAX_LAT - Constants.MIN_LAT));
            double lon = Constants.MIN_LON + (_random.NextDouble() * (Constants.MAX_LON - Constants.MIN_LON));

            var incident = new Incident
            {
                Id = ++_incidentCounter,
                Type = type,
                Location = new Coordinates(lat, lon),
                ReportTime = DateTime.Now
            };

            TotalIncidents++;
            if (type == IncidentType.PZ) FireIncidents++;
            else LocalThreats++;

            return incident;
        }

        public async Task HandleIncident(Incident incident)
        {
            ActiveIncidents.Add(incident);
            NotifyAll(incident);

            int requiredVehicles = _strategy.GetRequiredVehicles(incident.Type);

            var sortedStations = _stations.GetAll()
                .OrderBy(s => s.Location.DistanceTo(incident.Location))
                .ToList();

            int vehiclesToDispatch = requiredVehicles;

            foreach (var station in sortedStations)
            {
                if (vehiclesToDispatch <= 0) break;

                int available = station.AvailableVehiclesCount;
                if (available > 0)
                {
                    int toSend = Math.Min(available, vehiclesToDispatch);
                    await station.DispatchVehicles(incident, toSend);
                    vehiclesToDispatch -= toSend;
                }
            }

            IncidentOccurred?.Invoke(this, EventArgs.Empty);
            StatsUpdated?.Invoke(this, EventArgs.Empty);

            _ = Task.Run(async () =>
            {
                await Task.Delay(30000);
                ActiveIncidents.Remove(incident);
                if (incident.IsFalseAlarm) FalseAlarms++;
                StatsUpdated?.Invoke(this, EventArgs.Empty);
            });
        }
    }
}