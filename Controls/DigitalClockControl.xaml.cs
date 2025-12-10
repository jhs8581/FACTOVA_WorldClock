using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;
using FACTOVA_WorldClock.Services;
using FACTOVA_WorldClock.Models;

namespace FACTOVA_WorldClock.Controls
{
    public partial class DigitalClockControl : UserControl
    {
        private DispatcherTimer? _timer;
        private readonly List<DigitalClockItem> _clocks = new();

        public DigitalClockControl()
        {
            InitializeComponent();
            Loaded += DigitalClockControl_Loaded;
            Unloaded += DigitalClockControl_Unloaded;
        }

        private void DigitalClockControl_Loaded(object sender, RoutedEventArgs e)
        {
            CreateClocks();
            StartTimer();
        }

        private void DigitalClockControl_Unloaded(object sender, RoutedEventArgs e)
        {
            StopTimer();
        }

        private void CreateClocks()
        {
            RegionPanel.Children.Clear();
            _clocks.Clear();

            var locations = SettingsManager.Instance.GetEnabledLocations();
            var groupedLocations = locations.GroupBy(l => l.Region).OrderBy(g => g.Key);

            foreach (var regionGroup in groupedLocations)
            {
                var expander = new Expander
                {
                    Header = $"{regionGroup.Key} ({regionGroup.Count()})",
                    IsExpanded = true,
                    Margin = new Thickness(0, 0, 0, 10),
                    FontSize = 14,
                    FontWeight = FontWeights.Bold
                };

                var wrapPanel = new WrapPanel
                {
                    Orientation = Orientation.Horizontal,
                    Margin = new Thickness(10, 5, 10, 5)
                };

                foreach (var location in regionGroup)
                {
                    var clockItem = CreateClockItem(location);
                    _clocks.Add(clockItem);
                    wrapPanel.Children.Add(clockItem.Container);
                }

                expander.Content = wrapPanel;
                RegionPanel.Children.Add(expander);
            }

            UpdateAllClocks();
        }

        private DigitalClockItem CreateClockItem(WorldClockLocation location)
        {
            const double width = 140;
            const double margin = 10;

            var border = new Border
            {
                Width = width + margin * 2,
                MinHeight = 120,
                Margin = new Thickness(5),
                BorderBrush = Brushes.LightGray,
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(5),
                Background = new SolidColorBrush(Color.FromRgb(240, 248, 255))
            };

            var stackPanel = new StackPanel
            {
                Margin = new Thickness(margin),
                VerticalAlignment = VerticalAlignment.Center
            };

            var titleBlock = new TextBlock
            {
                Text = location.LocationName,
                FontSize = 14,
                FontWeight = FontWeights.Bold,
                HorizontalAlignment = HorizontalAlignment.Center,
                Margin = new Thickness(0, 0, 0, 10),
                TextWrapping = TextWrapping.Wrap,
                TextAlignment = TextAlignment.Center
            };

            var timeBlock = new TextBlock
            {
                FontSize = 28,
                FontWeight = FontWeights.Bold,
                HorizontalAlignment = HorizontalAlignment.Center,
                Foreground = new SolidColorBrush(Color.FromRgb(0, 100, 200)),
                Margin = new Thickness(0, 0, 0, 5)
            };

            var dateBlock = new TextBlock
            {
                FontSize = 12,
                HorizontalAlignment = HorizontalAlignment.Center,
                Foreground = Brushes.Gray
            };

            stackPanel.Children.Add(titleBlock);
            stackPanel.Children.Add(timeBlock);
            stackPanel.Children.Add(dateBlock);
            border.Child = stackPanel;

            return new DigitalClockItem
            {
                Container = border,
                Location = location,
                TimeBlock = timeBlock,
                DateBlock = dateBlock
            };
        }

        private void UpdateAllClocks()
        {
            foreach (var clock in _clocks)
            {
                UpdateClock(clock);
            }
        }

        private void UpdateClock(DigitalClockItem clock)
        {
            var now = DateTime.UtcNow.AddHours(clock.Location.UtcOffset);
            
            clock.TimeBlock.Text = now.ToString("HH:mm:ss");
            clock.DateBlock.Text = now.ToString("yyyy-MM-dd (ddd)");
        }

        private void StartTimer()
        {
            _timer = new DispatcherTimer
            {
                Interval = TimeSpan.FromSeconds(1)
            };
            _timer.Tick += (s, e) => UpdateAllClocks();
            _timer.Start();
        }

        private void StopTimer()
        {
            if (_timer != null)
            {
                _timer.Stop();
                _timer = null;
            }
        }

        public void RefreshClocks()
        {
            CreateClocks();
        }

        private class DigitalClockItem
        {
            public Border Container { get; set; } = null!;
            public WorldClockLocation Location { get; set; } = null!;
            public TextBlock TimeBlock { get; set; } = null!;
            public TextBlock DateBlock { get; set; } = null!;
        }
    }
}
