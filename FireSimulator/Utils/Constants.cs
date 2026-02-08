using System;

namespace FireSimulator.Utils
{
    public static class Constants
    {
        // Granice mapy Krakowa
        public const double MIN_LAT = 49.95855025648944;
        public const double MAX_LAT = 50.154564013341734;
        public const double MIN_LON = 19.688292482742394;
        public const double MAX_LON = 20.02470275868903;

        // Parametry symulacji
        public const int DEFAULT_VEHICLE_COUNT = 5;
        public const int ANIMATION_STEPS = 30;
        public const int ANIMATION_DELAY_MS = 100;
        public const int MIN_ACTION_TIME_MS = 5000;
        public const int MAX_ACTION_TIME_MS = 25000;
        public const int MIN_FALSE_ALARM_TIME_MS = 1000;
        public const int MAX_FALSE_ALARM_TIME_MS = 3000;
        public const int INCIDENT_DURATION_MS = 30000;

        // Prawdopodobieństwa
        public const int FALSE_ALARM_PROBABILITY = 5;  // 5%
        public const int LOCAL_THREAT_PROBABILITY = 70; // 70%

        // Parametry mapy tła
        public const int MAP_ZOOM_LEVEL = 11;
        public const double MAP_CENTER_LAT = 50.06;
        public const double MAP_CENTER_LON = 19.94;
        public const int MAP_TILE_SIZE = 256;
        public const int MAP_WIDTH = 800;
        public const int MAP_HEIGHT = 600;

        // Parametry UI
        public const int REFRESH_INTERVAL_MS = 100;
        public const int MIN_INCIDENT_INTERVAL_MS = 8000;
        public const int MAX_INCIDENT_INTERVAL_MS = 15000;
        public const int MAX_LOG_ENTRIES = 100;
    }
}