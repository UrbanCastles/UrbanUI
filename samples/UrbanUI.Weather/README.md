# UrbanUI Weather

A sample weather application demonstrating UrbanUI WPF controls with real-time weather data from Open-Meteo.

<p align="center">
  <img src="../../docs/images/readme-weather-dark.png" alt="Weather app in Glass/Dark theme" width="900" />
</p>

<p align="center">
  <img src="../../docs/images/readme-weather-light.png" alt="Weather app in Light theme" width="900" />
</p>

## Features

- Real-time weather data from Open-Meteo API
- Current conditions with temperature, feels-like, high/low
- 24-hour hourly forecast
- 10-day forecast with temperature ranges
- Weather detail tiles (UV, wind, humidity, pressure, sunrise/sunset)
- Responsive layout (breakpoints at 1000px, 600px, 400px minimum)
- Animated sky background based on conditions
- City search and favorites
- Multiple unit systems (°C/°F, km/h/mph, 12h/24h)
- Theme switching (Auto/Glass/Dark/Light)
- Offline support with cached data

## Running the Sample

```powershell
dotnet run --project samples/UrbanUI.Weather
```

## Switching to NuGet Package

After UrbanUI 0.12.0 is released on nuget.org, replace the ProjectReference with:

```xml
<PackageReference Include="UrbanUI.WPF" Version="0.12.0" />
```

## Data Source

Weather data provided by [Open-Meteo.com](https://open-meteo.com) (CC-BY 4.0 license).  
No API key required. Data is cached for 15 minutes to minimize requests.

## Architecture

- **MVVM pattern** with ViewModelBase and INotifyPropertyChanged
- **Services layer**: OpenMeteoClient, CacheService, SettingsService
- **Models**: WeatherData, GeocodingResult, WeatherSettings
- **Helpers**: WmoCodeMapper (WMO weather codes), UnitConverter
- **ViewModels**: WeatherViewModel, HourlyItemViewModel, DailyItemViewModel
- **Views**: MainWindow, HeroSection, HourlySection, ForecastSection, DetailTilesSection
- **Controls**: SkyBackground (animated), plus library controls (TemperatureRangeBar, WeatherGauge, SunArc, WindCompass, HourlyStrip)

## New Library Controls Used

- **TemperatureRangeBar**: Shows daily temperature range with current marker
- **WeatherGauge**: Circular gauge for UV index, humidity, pressure
- **SunArc**: Semicircular sunrise/sunset path with sun position
- **WindCompass**: Wind direction and speed indicator
- **HourlyStrip**: Horizontal scrolling hourly forecast
