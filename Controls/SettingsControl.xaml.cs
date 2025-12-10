using System;
using System.Windows;
using System.Windows.Controls;
using FACTOVA_WorldClock.Models;
using FACTOVA_WorldClock.Services;

namespace FACTOVA_WorldClock.Controls
{
    public partial class SettingsControl : UserControl
    {
        public event EventHandler? SettingsChanged;

        public SettingsControl()
        {
            InitializeComponent();
            Loaded += SettingsControl_Loaded;
        }

        private void SettingsControl_Loaded(object sender, RoutedEventArgs e)
        {
            LoadSettings();
        }

        private void LoadSettings()
        {
            LocationsDataGrid.ItemsSource = null;
            LocationsDataGrid.ItemsSource = SettingsManager.Instance.Locations;
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            var newLocation = new WorldClockLocation
            {
                LocationName = "새 위치",
                UtcOffset = 0,
                IsEnabled = true
            };

            SettingsManager.Instance.Locations.Add(newLocation);
            LocationsDataGrid.SelectedItem = newLocation;
            LocationsDataGrid.ScrollIntoView(newLocation);
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (LocationsDataGrid.SelectedItem is WorldClockLocation selectedLocation)
            {
                var result = MessageBox.Show(
                    $"'{selectedLocation.LocationName}'을(를) 삭제하시겠습니까?",
                    "삭제 확인",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    SettingsManager.Instance.Locations.Remove(selectedLocation);
                }
            }
            else
            {
                MessageBox.Show("삭제할 항목을 선택해주세요.", "알림", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                SettingsManager.Instance.SaveSettings();
                MessageBox.Show("설정이 저장되었습니다.", "저장 완료", MessageBoxButton.OK, MessageBoxImage.Information);
                
                SettingsChanged?.Invoke(this, EventArgs.Empty);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"설정 저장 중 오류가 발생했습니다: {ex.Message}", "오류", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
