using System;

namespace FireSimulator.Models
{
    public class Coordinates
    {
        public double Latitude { get; set; }
        public double Longitude { get; set; }

        public Coordinates(double lat, double lon)
        {
            Latitude = lat;
            Longitude = lon;
        }

        public double DistanceTo(Coordinates other)
        {
            double latDiff = Latitude - other.Latitude;
            double lonDiff = Longitude - other.Longitude;
            return Math.Sqrt(latDiff * latDiff + lonDiff * lonDiff);
        }

        public Coordinates Clone()
        {
            return new Coordinates(Latitude, Longitude);
        }
    }
}