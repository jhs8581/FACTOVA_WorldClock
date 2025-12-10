using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace FACTOVA_WorldClock.Models
{
    public class TimezoneInfo : INotifyPropertyChanged
    {
        private string _country = string.Empty;
        private string _city = string.Empty;
        private string _region = string.Empty;
        private double _utcOffset;
        private string _currentTime = string.Empty;

        public string Country
        {
            get => _country;
            set
            {
                if (_country != value)
                {
                    _country = value;
                    OnPropertyChanged();
                }
            }
        }

        public string City
        {
            get => _city;
            set
            {
                if (_city != value)
                {
                    _city = value;
                    OnPropertyChanged();
                }
            }
        }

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

        public double UtcOffset
        {
            get => _utcOffset;
            set
            {
                if (_utcOffset != value)
                {
                    _utcOffset = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(UtcOffsetDisplay));
                }
            }
        }

        public string UtcOffsetDisplay
        {
            get
            {
                var hours = (int)_utcOffset;
                var minutes = (int)((_utcOffset - hours) * 60);
                var sign = _utcOffset >= 0 ? "+" : "";
                return minutes == 0 
                    ? $"UTC {sign}{hours}:00" 
                    : $"UTC {sign}{hours}:{minutes:D2}";
            }
        }

        public string CurrentTime
        {
            get => _currentTime;
            set
            {
                if (_currentTime != value)
                {
                    _currentTime = value;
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
