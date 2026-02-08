// ============================================
// UI/MapRenderer.cs
// ============================================
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Net;
using System.Threading.Tasks;
using System.Windows.Forms;
using FireSimulator.Core;
using FireSimulator.Models;
using FireSimulator.Patterns.State;
using FireSimulator.Utils;

namespace FireSimulator.UI
{
    public class MapRenderer
    {
        private readonly Panel _mapPanel;
        private readonly SimulatorForm _form;
        private Image _backgroundMap;
        private bool _mapLoaded = false;

        public MapRenderer(Panel mapPanel, SimulatorForm form)
        {
            _mapPanel = mapPanel;
            _form = form;
        }

        /// <summary>
        /// Asynchronicznie ładuje mapę tła z OpenStreetMap
        /// </summary>
        public async void LoadMapBackground()
        {
            try
            {
                var (x, y) = CoordinateConverter.ToTileCoordinates(
                    Constants.MAP_CENTER_LAT, 
                    Constants.MAP_CENTER_LON, 
                    Constants.MAP_ZOOM_LEVEL
                );
                
                string url = $"https://tile.openstreetmap.org/{Constants.MAP_ZOOM_LEVEL}/{x}/{y}.png";
                
                using (var client = new WebClient())
                {
                    client.Headers.Add("User-Agent", "FireSimulator/1.0");
                    
                    var imageBytes = await client.DownloadDataTaskAsync(url);
                    using (var ms = new MemoryStream(imageBytes))
                    {
                        var tile = Image.FromStream(ms);
                        
                        // Utwórz większy obraz i powtórz tile
                        _backgroundMap = new Bitmap(Constants.MAP_WIDTH, Constants.MAP_HEIGHT);
                        using (var g = Graphics.FromImage(_backgroundMap))
                        {
                            g.SmoothingMode = SmoothingMode.HighQuality;
                            
                            // Wypełnij całe tło powtórzonym tile
                            for (int tx = 0; tx < Constants.MAP_WIDTH; tx += Constants.MAP_TILE_SIZE)
                            {
                                for (int ty = 0; ty < Constants.MAP_HEIGHT; ty += Constants.MAP_TILE_SIZE)
                                {
                                    g.DrawImage(tile, tx, ty, Constants.MAP_TILE_SIZE, Constants.MAP_TILE_SIZE);
                                }
                            }
                        }
                        
                        _mapLoaded = true;
                        _mapPanel.Invalidate();
                        _form.AddLog("✅ Mapa załadowana pomyślnie");
                    }
                }
            }
            catch (Exception ex)
            {
                _form.AddLog($"⚠️ Nie udało się pobrać mapy: {ex.Message}");
                _form.AddLog("ℹ️ Używam zastępczego tła");
                _mapLoaded = false;
            }
        }

        /// <summary>
        /// Renderuje całą mapę z elementami symulacji
        /// </summary>
        public void Render(Graphics g, CommandCenter commandCenter)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            
            DrawBackground(g);
            DrawStations(g, commandCenter);
            DrawVehicles(g, commandCenter);
            DrawIncidents(g, commandCenter);
        }

        /// <summary>
        /// Rysuje tło mapy
        /// </summary>
        private void DrawBackground(Graphics g)
        {
            if (_mapLoaded && _backgroundMap != null)
            {
                g.DrawImage(_backgroundMap, 0, 0, _mapPanel.Width, _mapPanel.Height);
                
                // Dodaj lekkie przyciemnienie dla lepszej widoczności
                using (var overlay = new SolidBrush(Color.FromArgb(30, 255, 255, 255)))
                {
                    g.FillRectangle(overlay, 0, 0, _mapPanel.Width, _mapPanel.Height);
                }
            }
            else
            {
                // Tło zastępcze
                g.Clear(Color.FromArgb(227, 242, 253));
                
                // Rysuj siatkę
                using (var pen = new Pen(Color.FromArgb(50, 200, 200, 200), 1))
                {
                    for (int i = 0; i < _mapPanel.Width; i += 50)
                        g.DrawLine(pen, i, 0, i, _mapPanel.Height);
                    
                    for (int i = 0; i < _mapPanel.Height; i += 50)
                        g.DrawLine(pen, 0, i, _mapPanel.Width, i);
                }
            }
        }

        /// <summary>
        /// Rysuje jednostki ratownicze (JRG)
        /// </summary>
        private void DrawStations(Graphics g, CommandCenter commandCenter)
        {
            var iterator = commandCenter.GetStations().CreateIterator();
            
            while (iterator.HasNext())
            {
                var station = iterator.Next();
                var point = CoordinateConverter.ToPoint(
                    station.Location, 
                    _mapPanel.Width, 
                    _mapPanel.Height
                );
                
                // Baza JRG - czerwony okrąg
                g.FillEllipse(Brushes.DarkRed, point.X - 8, point.Y - 8, 16, 16);
                g.DrawEllipse(new Pen(Color.Red, 2), point.X - 8, point.Y - 8, 16, 16);
                
                // Etykieta z nazwą i liczbą dostępnych pojazdów
                DrawStationLabel(g, station, point);
            }
        }

        /// <summary>
        /// Rysuje etykietę dla jednostki ratowniczej
        /// </summary>
        private void DrawStationLabel(Graphics g, FireStation station, Point point)
        {
            var text = $"{station.Name}\n({station.AvailableVehiclesCount}/5)";
            var font = new Font("Segoe UI", 7, FontStyle.Bold);
            var size = g.MeasureString(text, font);
            
            // Białe tło dla lepszej czytelności
            g.FillRectangle(
                new SolidBrush(Color.FromArgb(200, 255, 255, 255)), 
                point.X - size.Width / 2, 
                point.Y + 10, 
                size.Width, 
                size.Height
            );
            
            g.DrawString(text, font, Brushes.Black, point.X - size.Width / 2, point.Y + 10);
        }

        /// <summary>
        /// Rysuje wszystkie pojazdy
        /// </summary>
        private void DrawVehicles(Graphics g, CommandCenter commandCenter)
        {
            var iterator = commandCenter.GetStations().CreateIterator();
            
            while (iterator.HasNext())
            {
                var station = iterator.Next();
                
                foreach (var vehicle in station.AllVehicles)
                {
                    DrawVehicle(g, vehicle);
                }
            }
        }

        /// <summary>
        /// Rysuje pojedynczy pojazd
        /// </summary>
        private void DrawVehicle(Graphics g, Vehicle vehicle)
        {
            var vPoint = CoordinateConverter.ToPoint(
                vehicle.CurrentLocation, 
                _mapPanel.Width, 
                _mapPanel.Height
            );
            
            // Kolor zależny od stanu
            var color = vehicle.State == VehicleState.Available 
                ? Color.Blue 
                : Color.Gold;
            
            g.FillEllipse(new SolidBrush(color), vPoint.X - 4, vPoint.Y - 4, 8, 8);
            g.DrawEllipse(new Pen(Color.Black, 1), vPoint.X - 4, vPoint.Y - 4, 8, 8);

            // Linia do incydentu jeśli pojazd jest w akcji
            if (vehicle.AssignedIncident != null)
            {
                DrawVehicleRoute(g, vehicle, vPoint);
            }
        }

        /// <summary>
        /// Rysuje trasę pojazdu do incydentu
        /// </summary>
        private void DrawVehicleRoute(Graphics g, Vehicle vehicle, Point vPoint)
        {
            var incPoint = CoordinateConverter.ToPoint(
                vehicle.AssignedIncident.Location,
                _mapPanel.Width,
                _mapPanel.Height
            );
            
            using (var pen = new Pen(Color.Orange, 2) { DashStyle = DashStyle.Dash })
            {
                g.DrawLine(pen, vPoint, incPoint);
            }
        }

        /// <summary>
        /// Rysuje aktywne incydenty
        /// </summary>
        private void DrawIncidents(Graphics g, CommandCenter commandCenter)
        {
            foreach (var incident in commandCenter.ActiveIncidents)
            {
                DrawIncident(g, incident);
            }
        }

        /// <summary>
        /// Rysuje pojedynczy incydent z efektem pulsowania
        /// </summary>
        private void DrawIncident(Graphics g, Incident incident)
        {
            var point = CoordinateConverter.ToPoint(
                incident.Location,
                _mapPanel.Width,
                _mapPanel.Height
            );
            
            var color = incident.Type == IncidentType.PZ 
                ? Color.OrangeRed 
                : Color.Purple;
            
            // Pulsujący efekt
            int pulse = (int)(Math.Sin(DateTime.Now.Millisecond / 100.0) * 3 + 12);
            
            g.FillEllipse(
                new SolidBrush(Color.FromArgb(100, color)), 
                point.X - pulse, 
                point.Y - pulse, 
                pulse * 2, 
                pulse * 2
            );
            
            g.FillEllipse(new SolidBrush(color), point.X - 6, point.Y - 6, 12, 12);
            
            // Ikona zdarzenia
            var icon = incident.Type == IncidentType.PZ ? "🔥" : "⚠️";
            var font = new Font("Segoe UI", 10);
            g.DrawString(icon, font, Brushes.White, point.X - 8, point.Y - 8);
        }
    }
}