using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows.Threading;
using FACTOVA_WorldClock.Services;
using FACTOVA_WorldClock.Models;

namespace FACTOVA_WorldClock.Controls
{
    public partial class AnalogClockControl : UserControl
    {
        private DispatcherTimer? _timer;
        private readonly List<ClockItem> _clocks = new();

        public AnalogClockControl()
        {
            InitializeComponent();
            Loaded += AnalogClockControl_Loaded;
            Unloaded += AnalogClockControl_Unloaded;
        }

        private void AnalogClockControl_Loaded(object sender, RoutedEventArgs e)
        {
            CreateClocks();
            StartTimer();
        }

        private void AnalogClockControl_Unloaded(object sender, RoutedEventArgs e)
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

        private ClockItem CreateClockItem(WorldClockLocation location)
        {
            const double clockSize = 140;
            const double margin = 10;

            var border = new Border
            {
                Width = clockSize + margin * 2,
                Height = clockSize + margin * 4 + 50,
                Margin = new Thickness(5),
                BorderBrush = Brushes.LightGray,
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(5),
                Background = Brushes.White
            };

            var stackPanel = new StackPanel
            {
                Margin = new Thickness(margin)
            };

            var titleBlock = new TextBlock
            {
                Text = location.LocationName,
                FontSize = 14,
                FontWeight = FontWeights.Bold,
                HorizontalAlignment = HorizontalAlignment.Center,
                Margin = new Thickness(0, 0, 0, 5)
            };

            var canvas = new Canvas
            {
                Width = clockSize,
                Height = clockSize,
                Background = Brushes.White
            };

            var clockFace = new Ellipse
            {
                Width = clockSize,
                Height = clockSize,
                Stroke = Brushes.Black,
                StrokeThickness = 2,
                Fill = Brushes.White
            };
            Canvas.SetLeft(clockFace, 0);
            Canvas.SetTop(clockFace, 0);
            canvas.Children.Add(clockFace);

            for (int i = 0; i < 12; i++)
            {
                double angle = i * 30 * Math.PI / 180;
                double x1 = clockSize / 2 + Math.Sin(angle) * (clockSize / 2 - 10);
                double y1 = clockSize / 2 - Math.Cos(angle) * (clockSize / 2 - 10);
                double x2 = clockSize / 2 + Math.Sin(angle) * (clockSize / 2 - 5);
                double y2 = clockSize / 2 - Math.Cos(angle) * (clockSize / 2 - 5);

                var marker = new Line
                {
                    X1 = x1,
                    Y1 = y1,
                    X2 = x2,
                    Y2 = y2,
                    Stroke = Brushes.Black,
                    StrokeThickness = 2
                };
                canvas.Children.Add(marker);
            }

            var dateTextBlock = new TextBlock
            {
                FontSize = 10,
                FontWeight = FontWeights.Bold,
                HorizontalAlignment = HorizontalAlignment.Center,
                Foreground = Brushes.DarkSlateGray
            };
            Canvas.SetLeft(dateTextBlock, clockSize / 2 - 20);
            Canvas.SetTop(dateTextBlock, clockSize / 2 + 30);
            canvas.Children.Add(dateTextBlock);

            var hourHand = new Line
            {
                Stroke = Brushes.Black,
                StrokeThickness = 4,
                StrokeStartLineCap = PenLineCap.Round,
                StrokeEndLineCap = PenLineCap.Round
            };

            var minuteHand = new Line
            {
                Stroke = Brushes.DarkBlue,
                StrokeThickness = 3,
                StrokeStartLineCap = PenLineCap.Round,
                StrokeEndLineCap = PenLineCap.Round
            };

            var secondHand = new Line
            {
                Stroke = Brushes.Red,
                StrokeThickness = 1,
                StrokeStartLineCap = PenLineCap.Round,
                StrokeEndLineCap = PenLineCap.Round
            };

            var centerDot = new Ellipse
            {
                Width = 8,
                Height = 8,
                Fill = Brushes.Black
            };
            Canvas.SetLeft(centerDot, clockSize / 2 - 4);
            Canvas.SetTop(centerDot, clockSize / 2 - 4);

            canvas.Children.Add(hourHand);
            canvas.Children.Add(minuteHand);
            canvas.Children.Add(secondHand);
            canvas.Children.Add(centerDot);

            var timeBlock = new TextBlock
            {
                FontSize = 12,
                HorizontalAlignment = HorizontalAlignment.Center,
                Margin = new Thickness(0, 5, 0, 0)
            };

            var fullDateBlock = new TextBlock
            {
                FontSize = 11,
                HorizontalAlignment = HorizontalAlignment.Center,
                Foreground = Brushes.Gray,
                Margin = new Thickness(0, 2, 0, 0)
            };

            stackPanel.Children.Add(titleBlock);
            stackPanel.Children.Add(canvas);
            stackPanel.Children.Add(timeBlock);
            stackPanel.Children.Add(fullDateBlock);
            border.Child = stackPanel;

            return new ClockItem
            {
                Container = border,
                Location = location,
                Canvas = canvas,
                HourHand = hourHand,
                MinuteHand = minuteHand,
                SecondHand = secondHand,
                TimeBlock = timeBlock,
                DateTextBlock = dateTextBlock,
                FullDateBlock = fullDateBlock,
                ClockSize = clockSize
            };
        }

        private void UpdateAllClocks()
        {
            foreach (var clock in _clocks)
            {
                UpdateClock(clock);
            }
        }

        private void UpdateClock(ClockItem clock)
        {
            var now = DateTime.UtcNow.AddHours(clock.Location.UtcOffset);
            
            double hourAngle = (now.Hour % 12 + now.Minute / 60.0) * 30;
            double minuteAngle = (now.Minute + now.Second / 60.0) * 6;
            double secondAngle = now.Second * 6;

            UpdateHand(clock.HourHand, clock.ClockSize, hourAngle, clock.ClockSize / 2 * 0.5);
            UpdateHand(clock.MinuteHand, clock.ClockSize, minuteAngle, clock.ClockSize / 2 * 0.7);
            UpdateHand(clock.SecondHand, clock.ClockSize, secondAngle, clock.ClockSize / 2 * 0.85);

            clock.TimeBlock.Text = now.ToString("HH:mm:ss");
            clock.DateTextBlock.Text = now.ToString("dd");
            clock.FullDateBlock.Text = now.ToString("yyyy-MM-dd (ddd)");
        }

        private void UpdateHand(Line hand, double clockSize, double angle, double length)
        {
            double centerX = clockSize / 2;
            double centerY = clockSize / 2;
            
            double angleRad = (angle - 90) * Math.PI / 180;
            
            hand.X1 = centerX;
            hand.Y1 = centerY;
            hand.X2 = centerX + Math.Cos(angleRad) * length;
            hand.Y2 = centerY + Math.Sin(angleRad) * length;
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

        private class ClockItem
        {
            public Border Container { get; set; } = null!;
            public WorldClockLocation Location { get; set; } = null!;
            public Canvas Canvas { get; set; } = null!;
            public Line HourHand { get; set; } = null!;
            public Line MinuteHand { get; set; } = null!;
            public Line SecondHand { get; set; } = null!;
            public TextBlock TimeBlock { get; set; } = null!;
            public TextBlock DateTextBlock { get; set; } = null!;
            public TextBlock FullDateBlock { get; set; } = null!;
            public double ClockSize { get; set; }
        }
    }
}
