using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using FACTOVA_WorldClock.Models;
using FACTOVA_WorldClock.Services;

namespace FACTOVA_WorldClock.Controls
{
    public partial class TimezoneReferenceControl : UserControl
    {
        private List<TimezoneInfo> _allTimezones = new();
        private List<TimezoneInfo> _filteredTimezones = new();
        private DispatcherTimer? _timer;
        private bool _isPlaceholderActive = true;

        public TimezoneReferenceControl()
        {
            InitializeComponent();
            Loaded += TimezoneReferenceControl_Loaded;
            Unloaded += TimezoneReferenceControl_Unloaded;
        }

        private void TimezoneReferenceControl_Loaded(object sender, RoutedEventArgs e)
        {
            LoadTimezones();
            StartTimer();
        }

        private void TimezoneReferenceControl_Unloaded(object sender, RoutedEventArgs e)
        {
            StopTimer();
        }

        private void LoadTimezones()
        {
            _allTimezones = TimezoneDataService.GetAllTimezones();
            _filteredTimezones = new List<TimezoneInfo>(_allTimezones);
            UpdateDisplay();
        }

        private void UpdateDisplay()
        {
            TimezoneDataGrid.ItemsSource = null;
            TimezoneDataGrid.ItemsSource = _filteredTimezones;
        }

        private void UpdateCurrentTimes()
        {
            foreach (var timezone in _filteredTimezones)
            {
                var now = DateTime.UtcNow.AddHours(timezone.UtcOffset);
                timezone.CurrentTime = now.ToString("HH:mm:ss");
            }
            TimezoneDataGrid.Items.Refresh();
        }

        private void SearchTextBox_GotFocus(object sender, RoutedEventArgs e)
        {
            if (_isPlaceholderActive)
            {
                SearchTextBox.Text = string.Empty;
                SearchTextBox.Foreground = System.Windows.Media.Brushes.Black;
                _isPlaceholderActive = false;
            }
        }

        private void SearchTextBox_LostFocus(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(SearchTextBox.Text))
            {
                SearchTextBox.Text = "Search country or city...";
                SearchTextBox.Foreground = System.Windows.Media.Brushes.Gray;
                _isPlaceholderActive = true;
            }
        }

        private void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (_isPlaceholderActive) return;

            var searchText = SearchTextBox.Text.ToLower();
            
            if (string.IsNullOrWhiteSpace(searchText))
            {
                _filteredTimezones = new List<TimezoneInfo>(_allTimezones);
            }
            else
            {
                _filteredTimezones = _allTimezones
                    .Where(tz => tz.Country.ToLower().Contains(searchText) || 
                                 tz.City.ToLower().Contains(searchText) ||
                                 tz.Region.ToLower().Contains(searchText))
                    .ToList();
            }
            
            UpdateDisplay();
        }

        private void ClearButton_Click(object sender, RoutedEventArgs e)
        {
            SearchTextBox.Text = "Search country or city...";
            SearchTextBox.Foreground = System.Windows.Media.Brushes.Gray;
            _isPlaceholderActive = true;
            _filteredTimezones = new List<TimezoneInfo>(_allTimezones);
            UpdateDisplay();
        }

        private void AddToClock_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.DataContext is TimezoneInfo timezone)
            {
                var newLocation = new WorldClockLocation
                {
                    LocationName = $"{timezone.City}, {timezone.Country}",
                    UtcOffset = timezone.UtcOffset,
                    Region = timezone.Region,
                    IsEnabled = true
                };

                SettingsManager.Instance.Locations.Add(newLocation);
                
                MessageBox.Show(
                    $"'{newLocation.LocationName}' added to your clocks!\nGo to Settings tab to save.",
                    "Location Added",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }
        }

        private void StartTimer()
        {
            _timer = new DispatcherTimer
            {
                Interval = TimeSpan.FromSeconds(1)
            };
            _timer.Tick += (s, e) => UpdateCurrentTimes();
            _timer.Start();
            UpdateCurrentTimes();
        }

        private void StopTimer()
        {
            if (_timer != null)
            {
                _timer.Stop();
                _timer = null;
            }
        }
    }
}
