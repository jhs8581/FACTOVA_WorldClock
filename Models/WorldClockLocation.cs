using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace FACTOVA_WorldClock.Models
{
    /// <summary>
    /// 세계 시계 위치 정보
    /// </summary>
    public class WorldClockLocation : INotifyPropertyChanged
    {
        private int _id;
        private string _locationName = string.Empty;
        private double _utcOffset;
        private string? _timeZoneId;
        private bool _isEnabled = true;
        private string _region = "Asia";

        /// <summary>
        /// 고유 ID
        /// </summary>
        public int Id
        {
            get => _id;
            set
            {
                if (_id != value)
                {
                    _id = value;
                    OnPropertyChanged();
                }
            }
        }

        /// <summary>
        /// 나라/법인명
        /// </summary>
        public string LocationName
        {
            get => _locationName;
            set
            {
                if (_locationName != value)
                {
                    _locationName = value;
                    OnPropertyChanged();
                }
            }
        }

        /// <summary>
        /// UTC 시차 (시간 단위)
        /// </summary>
        public double UtcOffset
        {
            get => _utcOffset;
            set
            {
                if (_utcOffset != value)
                {
                    _utcOffset = value;
                    OnPropertyChanged();
                }
            }
        }

        /// <summary>
        /// 시간대 ID (예: "Korea Standard Time")
        /// </summary>
        public string? TimeZoneId
        {
            get => _timeZoneId;
            set
            {
                if (_timeZoneId != value)
                {
                    _timeZoneId = value;
                    OnPropertyChanged();
                }
            }
        }

        /// <summary>
        /// 사용 여부
        /// </summary>
        public bool IsEnabled
        {
            get => _isEnabled;
            set
            {
                if (_isEnabled != value)
                {
                    _isEnabled = value;
                    OnPropertyChanged();
                }
            }
        }

        /// <summary>
        /// 지역
        /// </summary>
        public string Region
        {
            get => _region;
            set
            {
                if (_region != value)
                {
                    _region = value;
                    OnPropertyChanged();
                }
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
