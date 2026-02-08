using System;
using System.Drawing;
using FireSimulator.Models;

namespace FireSimulator.Utils
{
    public static class CoordinateConverter
    {
        /// <summary>
        /// Konwertuje współrzędne geograficzne na punkt na panelu
        /// </summary>
        public static Point ToPoint(Coordinates coords, int panelWidth, int panelHeight)
        {
            double x = ((coords.Longitude - Constants.MIN_LON) / 
                       (Constants.MAX_LON - Constants.MIN_LON)) * (panelWidth - 40) + 20;
            
            double y = ((Constants.MAX_LAT - coords.Latitude) / 
                       (Constants.MAX_LAT - Constants.MIN_LAT)) * (panelHeight - 40) + 20;
            
            return new Point((int)x, (int)y);
        }

        /// <summary>
        /// Konwertuje punkt na panelu na współrzędne geograficzne
        /// </summary>
        public static Coordinates ToCoordinates(Point point, int panelWidth, int panelHeight)
        {
            double longitude = Constants.MIN_LON + 
                             ((point.X - 20.0) / (panelWidth - 40)) * 
                             (Constants.MAX_LON - Constants.MIN_LON);
            
            double latitude = Constants.MAX_LAT - 
                            ((point.Y - 20.0) / (panelHeight - 40)) * 
                            (Constants.MAX_LAT - Constants.MIN_LAT);
            
            return new Coordinates(latitude, longitude);
        }

        /// <summary>
        /// Konwertuje współrzędne geograficzne na tile OpenStreetMap
        /// </summary>
        public static (int x, int y) ToTileCoordinates(double lat, double lon, int zoom)
        {
            int n = (int)Math.Pow(2, zoom);
            int x = (int)((lon + 180.0) / 360.0 * n);
            
            double latRad = lat * Math.PI / 180.0;
            int y = (int)((1.0 - Math.Log(Math.Tan(latRad) + 1.0 / Math.Cos(latRad)) / Math.PI) / 2.0 * n);
            
            return (x, y);
        }

        /// <summary>
        /// Oblicza odległość w kilometrach między dwoma punktami (formuła Haversine)
        /// </summary>
        public static double CalculateDistanceKm(Coordinates coord1, Coordinates coord2)
        {
            const double R = 6371; // Promień Ziemi w km

            double lat1Rad = coord1.Latitude * Math.PI / 180;
            double lat2Rad = coord2.Latitude * Math.PI / 180;
            double deltaLat = (coord2.Latitude - coord1.Latitude) * Math.PI / 180;
            double deltaLon = (coord2.Longitude - coord1.Longitude) * Math.PI / 180;

            double a = Math.Sin(deltaLat / 2) * Math.Sin(deltaLat / 2) +
                      Math.Cos(lat1Rad) * Math.Cos(lat2Rad) *
                      Math.Sin(deltaLon / 2) * Math.Sin(deltaLon / 2);
            
            double c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));

            return R * c;
        }
    }
}