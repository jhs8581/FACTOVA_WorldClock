# FACTOVA World Clock

A modern world clock application built with WPF and .NET 8, featuring analog and digital clocks for multiple time zones around the world.

![.NET 8](https://img.shields.io/badge/.NET-8.0-512BD4)
![Platform](https://img.shields.io/badge/platform-Windows-blue)
![License](https://img.shields.io/badge/license-MIT-green)

## Features

### ?? Multiple Clock Views
- **Analog Clocks**: Classic analog clock faces with hour, minute, and second hands
- **Digital Clocks**: Modern digital time display
- Both views show current time and date

### ?? Region-Based Organization
- Clocks grouped by regions (Asia, Middle East, Southeast Asia, Europe, Americas, Oceania, Africa)
- Collapsible/expandable region groups for better organization
- Easy navigation through different time zones

### ?? Advanced Time Zone Support
- Support for standard UTC offsets (-12 to +14)
- **Half-hour offsets** (e.g., India UTC+5:30, Iran UTC+3:30)
- **Quarter-hour offsets** (e.g., Nepal UTC+5:45)

### ?? Timezone Reference
- Comprehensive database of 150+ cities worldwide
- Search by country, city, or region
- Real-time current time display for all locations
- One-click add to your clock collection

### ?? Persistent Storage
- SQLite database for saving settings
- All clock configurations persist between sessions
- Easy backup and restore

### ?? Customizable Settings
- Add/remove locations
- Enable/disable individual clocks
- Assign regions to locations
- Adjust UTC offsets

## Screenshots

### Analog Clock View
Shows multiple analog clocks grouped by region with collapsible sections.

### Digital Clock View
Clean digital time display with date information.

### Timezone Reference
Search and browse 150+ cities worldwide with real-time information.

### Settings
Manage your clock locations and preferences.

## Installation

### Download Release

1. Go to [Releases](https://github.com/jhs8581/FACTOVA_WorldClock/releases)
2. Download the latest version:
   - `FACTOVA_WorldClock-win-x64.zip` for 64-bit Windows
   - `FACTOVA_WorldClock-win-x86.zip` for 32-bit Windows
3. Extract the ZIP file
4. Run `FACTOVA_WorldClock.exe`

### Build from Source

Requirements:
- .NET 8.0 SDK
- Visual Studio 2022 or later (recommended)

```bash
# Clone repository
git clone https://github.com/jhs8581/FACTOVA_WorldClock.git
cd FACTOVA_WorldClock

# Restore dependencies
dotnet restore

# Build
dotnet build --configuration Release

# Run
dotnet run --configuration Release
```

## Usage

### Adding a New Clock

**Method 1: Using Timezone Reference**
1. Click the **Timezone Reference** tab
2. Search for a country or city
3. Click **Add to Clock** button
4. Go to **Settings** tab and click **Save**

**Method 2: Using Settings**
1. Click the **Settings** tab
2. Click the **Add** button
3. Edit the location name, region, and UTC offset
4. Click **Save**

### Organizing Clocks
- Clocks are automatically grouped by region
- Click region headers to collapse/expand groups
- Use the **Enable/Disable** checkbox in Settings to show/hide clocks

### Searching Timezones
1. Go to **Timezone Reference** tab
2. Type country or city name in search box
3. View matching results with current time
4. Click **Clear** to reset search

## Default Locations

The application comes with 17 pre-configured locations:

### Asia
- Seoul, Korea (UTC +9:00)
- Tokyo, Japan (UTC +9:00)
- Beijing, China (UTC +8:00)
- Mumbai, India (UTC +5:30)
- Kathmandu, Nepal (UTC +5:45)

### Middle East
- Dubai, UAE (UTC +4:00)
- Tehran, Iran (UTC +3:30)

### Southeast Asia
- Bangkok, Thailand (UTC +7:00)
- Singapore (UTC +8:00)
- Yangon, Myanmar (UTC +6:30)

### Europe
- London, UK (UTC +0:00)
- Paris, France (UTC +1:00)

### Americas
- New York, USA (UTC -5:00)
- Los Angeles, USA (UTC -8:00)
- St. John's, Canada (UTC -3:30)

### Oceania
- Sydney, Australia (UTC +10:00)
- Adelaide, Australia (UTC +9:30)

## Technology Stack

- **Framework**: .NET 8.0
- **UI**: WPF (Windows Presentation Foundation)
- **Database**: SQLite (Microsoft.Data.Sqlite)
- **Architecture**: MVVM pattern with ObservableCollection
- **Data Binding**: Two-way binding for real-time updates

## Project Structure

```
FACTOVA_WorldClock/
戍式式 Controls/              # User controls for different views
弛   戍式式 AnalogClockControl.xaml(.cs)
弛   戍式式 DigitalClockControl.xaml(.cs)
弛   戍式式 SettingsControl.xaml(.cs)
弛   戌式式 TimezoneReferenceControl.xaml(.cs)
戍式式 Models/                # Data models
弛   戍式式 WorldClockLocation.cs
弛   戌式式 TimezoneInfo.cs
戍式式 Services/              # Business logic services
弛   戍式式 DatabaseService.cs
弛   戍式式 SettingsManager.cs
弛   戌式式 TimezoneDataService.cs
戍式式 MainWindow.xaml(.cs)   # Main application window
戌式式 App.xaml(.cs)          # Application entry point
```

## Data Storage

Settings are stored in an SQLite database file:
- **Location**: Same directory as the executable
- **Filename**: `FACTOVA_WorldClock.db`
- **Tables**: Locations (Id, LocationName, UtcOffset, TimeZoneId, IsEnabled, Region)

## Creating a Release

### Using GitHub (Automated)

1. **Create and push a tag**:
   ```bash
   git tag v1.0.0
   git push origin v1.0.0
   ```

2. **Automatic build**: GitHub Actions will automatically:
   - Build the application
   - Create x64 and x86 packages
   - Create a GitHub release
   - Upload release assets

### Version Numbering

Use semantic versioning: `v{major}.{minor}.{patch}`
- `v1.0.0` - First release
- `v1.1.0` - New features
- `v1.0.1` - Bug fixes

## Contributing

Contributions are welcome! Please feel free to submit a Pull Request.

1. Fork the repository
2. Create your feature branch (`git checkout -b feature/AmazingFeature`)
3. Commit your changes (`git commit -m 'Add some AmazingFeature'`)
4. Push to the branch (`git push origin feature/AmazingFeature`)
5. Open a Pull Request

## License

This project is licensed under the MIT License - see the LICENSE file for details.

## Author

**FACTOVA**
- GitHub: [@jhs8581](https://github.com/jhs8581)

## Acknowledgments

- Built with .NET 8 and WPF
- SQLite for data persistence
- GitHub Actions for automated releases

---

Made with ?? by FACTOVA
