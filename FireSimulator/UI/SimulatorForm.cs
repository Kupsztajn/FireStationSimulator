using System;
using System.Drawing;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using FireSimulator.Core;
using FireSimulator.Models;
using FireSimulator.Patterns.Strategy;
using FireSimulator.Patterns.State;

namespace FireSimulator.UI
{
    public class SimulatorForm : Form
    {
        private CommandCenter _commandCenter;
        private MapRenderer _mapRenderer;
        private Panel mapPanel;
        private Panel controlPanel;
        private Label statsLabel;
        private ListBox logListBox;
        private Button startButton;
        private Button stopButton;
        private Button generateButton;
        private System.Windows.Forms.Timer refreshTimer;
        private bool isRunning = false;
        private CancellationTokenSource cancellationToken;

        public SimulatorForm()
        {
            this.DoubleBuffered = true;
            this.SetStyle(ControlStyles.OptimizedDoubleBuffer | 
                          ControlStyles.AllPaintingInWmPaint | 
                          ControlStyles.UserPaint, true);
            this.UpdateStyles();
            
            InitializeUI();
            InitializeSimulation();
            _mapRenderer = new MapRenderer(mapPanel, this);
            _mapRenderer.LoadMapBackground();
        }

        private void InitializeUI()
        {
            this.Text = "Symulator PSP Kraków - Wzorce Projektowe";
            this.Size = new Size(1400, 900);
            this.StartPosition = FormStartPosition.CenterScreen;

            controlPanel = new Panel
            {
                Dock = DockStyle.Left,
                Width = 300,
                BackColor = Color.FromArgb(44, 62, 80),
                Padding = new Padding(10)
            };

            var titleLabel = new Label
            {
                Text = "SYMULATOR PSP KRAKÓW",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Height = 60,
                Dock = DockStyle.Top
            };
            controlPanel.Controls.Add(titleLabel);

            CreateButtons();
            CreateStatsPanel();
            CreateLogPanel();

            mapPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White
            };
            mapPanel.Paint += MapPanel_Paint;
            
            typeof(Panel).InvokeMember("DoubleBuffered",
                System.Reflection.BindingFlags.SetProperty | 
                System.Reflection.BindingFlags.Instance | 
                System.Reflection.BindingFlags.NonPublic,
                null, mapPanel, new object[] { true });

            CreateLegend();

            this.Controls.Add(mapPanel);
            this.Controls.Add(controlPanel);

            refreshTimer = new System.Windows.Forms.Timer { Interval = 100 };
            refreshTimer.Tick += (s, e) => mapPanel.Invalidate();
            refreshTimer.Start();
        }

        private void CreateButtons()
        {
            var buttonPanel = new Panel { Dock = DockStyle.Top, Height = 150, Padding = new Padding(0, 10, 0, 0) };
            
            startButton = new Button
            {
                Text = "▶ START SYMULACJI",
                Dock = DockStyle.Top,
                Height = 40,
                BackColor = Color.FromArgb(46, 204, 113),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Margin = new Padding(0, 5, 0, 5)
            };
            startButton.FlatAppearance.BorderSize = 0;
            startButton.Click += StartButton_Click;

            stopButton = new Button
            {
                Text = "⬛ STOP SYMULACJI",
                Dock = DockStyle.Top,
                Height = 40,
                BackColor = Color.FromArgb(231, 76, 60),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Enabled = false,
                Margin = new Padding(0, 5, 0, 5)
            };
            stopButton.FlatAppearance.BorderSize = 0;
            stopButton.Click += StopButton_Click;

            generateButton = new Button
            {
                Text = "🚨 WYGENERUJ ZDARZENIE",
                Dock = DockStyle.Top,
                Height = 40,
                BackColor = Color.FromArgb(52, 152, 219),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Margin = new Padding(0, 5, 0, 5)
            };
            generateButton.FlatAppearance.BorderSize = 0;
            generateButton.Click += GenerateButton_Click;

            buttonPanel.Controls.Add(generateButton);
            buttonPanel.Controls.Add(stopButton);
            buttonPanel.Controls.Add(startButton);
            controlPanel.Controls.Add(buttonPanel);
        }

        private void CreateStatsPanel()
        {
            var statsPanel = new Panel { Dock = DockStyle.Top, Height = 200, Padding = new Padding(0, 10, 0, 0) };
            var statsTitle = new Label
            {
                Text = "STATYSTYKI",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Dock = DockStyle.Top,
                Height = 30,
                TextAlign = ContentAlignment.MiddleLeft
            };
            statsLabel = new Label
            {
                Dock = DockStyle.Fill,
                ForeColor = Color.FromArgb(236, 240, 241),
                Font = new Font("Consolas", 9),
                Padding = new Padding(5)
            };
            statsPanel.Controls.Add(statsLabel);
            statsPanel.Controls.Add(statsTitle);
            controlPanel.Controls.Add(statsPanel);
        }

        private void CreateLogPanel()
        {
            var logPanel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 10, 0, 0) };
            var logTitle = new Label
            {
                Text = "LOG ZDARZEŃ",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Dock = DockStyle.Top,
                Height = 30,
                TextAlign = ContentAlignment.MiddleLeft
            };
            logListBox = new ListBox
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(52, 73, 94),
                ForeColor = Color.White,
                Font = new Font("Consolas", 8),
                BorderStyle = BorderStyle.None
            };
            logPanel.Controls.Add(logListBox);
            logPanel.Controls.Add(logTitle);
            controlPanel.Controls.Add(logPanel);
        }

        private void CreateLegend()
        {
            var legendPanel = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 60,
                BackColor = Color.FromArgb(236, 240, 241),
                Padding = new Padding(20, 10, 20, 10)
            };
            
            var legendLabel = new Label
            {
                Text = "🔴 JRG (czerwony) | 🔵 Pojazd dostępny (niebieski) | 🟡 Pojazd w akcji (żółty) | " +
                       "🔥 Pożar (pomarańczowy) | ⚠️ Miejscowe zagrożenie (fioletowy)",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.FromArgb(44, 62, 80)
            };
            legendPanel.Controls.Add(legendLabel);
            this.Controls.Add(legendPanel);
        }

        private void InitializeSimulation()
        {
            var stations = new FireStationCollection();
            
            stations.Add(new FireStation("JRG-1", new Coordinates(50.0619, 19.9368)));
            stations.Add(new FireStation("JRG-2", new Coordinates(50.0833, 19.9167)));
            stations.Add(new FireStation("JRG-3", new Coordinates(50.0281, 19.9456)));
            stations.Add(new FireStation("JRG-4", new Coordinates(50.0903, 20.0328)));
            stations.Add(new FireStation("JRG-5", new Coordinates(50.0147, 19.9489)));
            stations.Add(new FireStation("JRG-6", new Coordinates(50.0936, 19.8992)));
            stations.Add(new FireStation("JRG-7", new Coordinates(50.0394, 20.0011)));
            stations.Add(new FireStation("JRG Szkoła", new Coordinates(50.0850, 19.8950)));
            stations.Add(new FireStation("JRG Skawina", new Coordinates(49.9750, 19.8333)));
            stations.Add(new FireStation("LSP Balice", new Coordinates(50.0775, 19.7848)));

            _commandCenter = new CommandCenter(stations, new FireDispatchStrategy());
            _commandCenter.StatsUpdated += (s, e) => UpdateStats();
            _commandCenter.IncidentOccurred += (s, e) => mapPanel.Invalidate();

            var iterator = stations.CreateIterator();
            while (iterator.HasNext())
            {
                var station = iterator.Next();
                station.StatusChanged += (s, e) => mapPanel.Invalidate();
            }

            UpdateStats();
        }

        private void MapPanel_Paint(object sender, PaintEventArgs e)
        {
            _mapRenderer.Render(e.Graphics, _commandCenter);
        }

        public void UpdateStats()
        {
            if (statsLabel.InvokeRequired)
            {
                statsLabel.Invoke(new Action(UpdateStats));
                return;
            }

            var iterator = _commandCenter.GetStations().CreateIterator();
            int totalAvailable = 0;
            int totalBusy = 0;

            while (iterator.HasNext())
            {
                var station = iterator.Next();
                totalAvailable += station.AvailableVehiclesCount;
                totalBusy += (5 - station.AvailableVehiclesCount);
            }

            statsLabel.Text = $"Łączna liczba zdarzeń: {_commandCenter.TotalIncidents}\n" +
                             $"Pożary (PZ): {_commandCenter.FireIncidents}\n" +
                             $"Miejscowe zagr. (MZ): {_commandCenter.LocalThreats}\n" +
                             $"Alarmy fałszywe: {_commandCenter.FalseAlarms}\n" +
                             $"Aktywne zdarzenia: {_commandCenter.ActiveIncidents.Count}\n\n" +
                             $"Dostępne pojazdy: {totalAvailable}\n" +
                             $"Pojazdy w akcji: {totalBusy}";
        }

        private async void StartButton_Click(object sender, EventArgs e)
        {
            isRunning = true;
            startButton.Enabled = false;
            stopButton.Enabled = true;
            generateButton.Enabled = false;
            cancellationToken = new CancellationTokenSource();

            AddLog("✅ Symulacja uruchomiona");

            _ = Task.Run(async () =>
            {
                var random = new Random();
                while (isRunning && !cancellationToken.Token.IsCancellationRequested)
                {
                    var incident = _commandCenter.GenerateRandomIncident();
                    AddLog($"🚨 Nowe zdarzenie #{incident.Id}: {incident.Type} w {incident.Location.Latitude:F4}, {incident.Location.Longitude:F4}");
                    await _commandCenter.HandleIncident(incident);
                    
                    await Task.Delay(random.Next(8000, 15000), cancellationToken.Token);
                }
            }, cancellationToken.Token);
        }

        private void StopButton_Click(object sender, EventArgs e)
        {
            isRunning = false;
            cancellationToken?.Cancel();
            startButton.Enabled = true;
            stopButton.Enabled = false;
            generateButton.Enabled = true;
            AddLog("⛔ Symulacja zatrzymana");
        }

        private async void GenerateButton_Click(object sender, EventArgs e)
        {
            var incident = _commandCenter.GenerateRandomIncident();
            AddLog($"🚨 Ręczne zgłoszenie #{incident.Id}: {incident.Type}");
            await _commandCenter.HandleIncident(incident);
        }

        public void AddLog(string message)
        {
            if (logListBox.InvokeRequired)
            {
                logListBox.Invoke(new Action<string>(AddLog), message);
                return;
            }

            logListBox.Items.Insert(0, $"[{DateTime.Now:HH:mm:ss}] {message}");
            if (logListBox.Items.Count > 100)
                logListBox.Items.RemoveAt(logListBox.Items.Count - 1);
        }
    }
}