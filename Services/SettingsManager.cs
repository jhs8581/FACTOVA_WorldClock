using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using FACTOVA_WorldClock.Models;

namespace FACTOVA_WorldClock.Services
{
    /// <summary>
    /// 설정 관리 서비스
    /// </summary>
    public class SettingsManager
    {
        private static SettingsManager? _instance;
        public static SettingsManager Instance => _instance ??= new SettingsManager();

        public ObservableCollection<WorldClockLocation> Locations { get; private set; }

        private SettingsManager()
        {
            Locations = new ObservableCollection<WorldClockLocation>();
            LoadSettings();
        }

        /// <summary>
        /// 설정 로드
        /// </summary>
        public void LoadSettings()
        {
            try
            {
                var locations = DatabaseService.Instance.LoadLocations();
                
                Locations.Clear();
                if (locations.Count > 0)
                {
                    foreach (var location in locations)
                    {
                        Locations.Add(location);
                    }
                }
                else
                {
                    LoadDefaultSettings();
                }
            }
            catch
            {
                LoadDefaultSettings();
            }
        }

        /// <summary>
        /// 설정 저장
        /// </summary>
        public void SaveSettings()
        {
            try
            {
                DatabaseService.Instance.SaveLocations(Locations.ToList());
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"설정 저장 실패: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// 기본 설정 로드
        /// </summary>
        private void LoadDefaultSettings()
        {
            Locations.Clear();
            var defaultLocations = new[]
            {
                new WorldClockLocation { LocationName = "Seoul, Korea", UtcOffset = 9, TimeZoneId = "Korea Standard Time", IsEnabled = true, Region = "Asia" },
                new WorldClockLocation { LocationName = "Tokyo, Japan", UtcOffset = 9, TimeZoneId = "Tokyo Standard Time", IsEnabled = true, Region = "Asia" },
                new WorldClockLocation { LocationName = "Beijing, China", UtcOffset = 8, TimeZoneId = "China Standard Time", IsEnabled = true, Region = "Asia" },
                new WorldClockLocation { LocationName = "Mumbai, India", UtcOffset = 5.5, TimeZoneId = "India Standard Time", IsEnabled = true, Region = "Asia" },
                new WorldClockLocation { LocationName = "Kathmandu, Nepal", UtcOffset = 5.75, TimeZoneId = "Nepal Standard Time", IsEnabled = true, Region = "Asia" },
                
                new WorldClockLocation { LocationName = "Dubai, UAE", UtcOffset = 4, TimeZoneId = "Arabian Standard Time", IsEnabled = true, Region = "Middle East" },
                new WorldClockLocation { LocationName = "Tehran, Iran", UtcOffset = 3.5, TimeZoneId = "Iran Standard Time", IsEnabled = true, Region = "Middle East" },
                
                new WorldClockLocation { LocationName = "Bangkok, Thailand", UtcOffset = 7, TimeZoneId = "SE Asia Standard Time", IsEnabled = true, Region = "Southeast Asia" },
                new WorldClockLocation { LocationName = "Singapore", UtcOffset = 8, TimeZoneId = "Singapore Standard Time", IsEnabled = true, Region = "Southeast Asia" },
                new WorldClockLocation { LocationName = "Yangon, Myanmar", UtcOffset = 6.5, TimeZoneId = "Myanmar Standard Time", IsEnabled = true, Region = "Southeast Asia" },
                
                new WorldClockLocation { LocationName = "London, UK", UtcOffset = 0, TimeZoneId = "GMT Standard Time", IsEnabled = true, Region = "Europe" },
                new WorldClockLocation { LocationName = "Paris, France", UtcOffset = 1, TimeZoneId = "Romance Standard Time", IsEnabled = true, Region = "Europe" },
                
                new WorldClockLocation { LocationName = "New York, USA", UtcOffset = -5, TimeZoneId = "Eastern Standard Time", IsEnabled = true, Region = "Americas" },
                new WorldClockLocation { LocationName = "Los Angeles, USA", UtcOffset = -8, TimeZoneId = "Pacific Standard Time", IsEnabled = true, Region = "Americas" },
                new WorldClockLocation { LocationName = "St. John's, Canada", UtcOffset = -3.5, TimeZoneId = "Newfoundland Standard Time", IsEnabled = true, Region = "Americas" },
                
                new WorldClockLocation { LocationName = "Sydney, Australia", UtcOffset = 10, TimeZoneId = "AUS Eastern Standard Time", IsEnabled = true, Region = "Oceania" },
                new WorldClockLocation { LocationName = "Adelaide, Australia", UtcOffset = 9.5, TimeZoneId = "Cen. Australia Standard Time", IsEnabled = true, Region = "Oceania" }
            };

            foreach (var location in defaultLocations)
            {
                Locations.Add(location);
            }

            SaveSettings();
        }

        /// <summary>
        /// 활성화된 위치 목록 가져오기
        /// </summary>
        public IEnumerable<WorldClockLocation> GetEnabledLocations()
        {
            return Locations.Where(l => l.IsEnabled);
        }
    }
}
