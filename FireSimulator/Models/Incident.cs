using System;

namespace FireSimulator.Models
{
    public class Incident
    {
        public int Id { get; set; }
        public IncidentType Type { get; set; }
        public Coordinates Location { get; set; }
        public DateTime ReportTime { get; set; }
        public bool IsActive { get; set; } = true;
        public bool IsFalseAlarm { get; set; } = false;
    }
}