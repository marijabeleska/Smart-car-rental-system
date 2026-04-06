using System.Globalization;
using System.Text.Json;
using SmartCarRental.Domain.DTOs;
using SmartCarRental.Service.Interface;

namespace SmartCarRental.Service.Implementation
{
    public class WeatherService : IWeatherService
    {
        private readonly HttpClient _httpClient;

        public WeatherService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<WeatherRecommendationDto> GetRecommendationAsync(
            Guid carId,
            string carName,
            string city,
            DateTime date)
        {
            var result = new WeatherRecommendationDto
            {
                CarId = carId,
                CarName = carName,
                SelectedDate = date,
                LocationName = city
            };

            var selectedDate = date.ToString("yyyy-MM-dd");

            var geoUrl =
                $"https://geocoding-api.open-meteo.com/v1/search?name={Uri.EscapeDataString(city)}&count=1&language=en&format=json";

            var geoResponse = await _httpClient.GetAsync(geoUrl);
            if (!geoResponse.IsSuccessStatusCode)
            {
                result.Success = false;
                result.Message = "Unable to fetch location coordinates.";
                return result;
            }

            var geoJson = await geoResponse.Content.ReadAsStringAsync();
            var geoData = JsonSerializer.Deserialize<GeocodingResponseDto>(geoJson);

            var location = geoData?.Results?.FirstOrDefault();
            if (location == null)
            {
                result.Success = false;
                result.Message = "Location not found.";
                return result;
            }

            var latitude = location.Latitude.ToString(CultureInfo.InvariantCulture);
            var longitude = location.Longitude.ToString(CultureInfo.InvariantCulture);

            var forecastUrl =
                $"https://api.open-meteo.com/v1/forecast?latitude={latitude}&longitude={longitude}&daily=weather_code,temperature_2m_max&timezone=auto&start_date={selectedDate}&end_date={selectedDate}";

            var forecastResponse = await _httpClient.GetAsync(forecastUrl);
            if (!forecastResponse.IsSuccessStatusCode)
            {
                var errorBody = await forecastResponse.Content.ReadAsStringAsync();

                result.Success = false;
                result.Message = $"Unable to fetch weather forecast. API response: {errorBody}";
                return result;
            }

            var forecastJson = await forecastResponse.Content.ReadAsStringAsync();
            var forecastData = JsonSerializer.Deserialize<WeatherForecastResponseDto>(forecastJson);

            if (forecastData?.Daily?.WeatherCode == null || !forecastData.Daily.WeatherCode.Any())
            {
                result.Success = false;
                result.Message = "No weather data found for the selected date.";
                return result;
            }

            int weatherCode = forecastData.Daily.WeatherCode.First();
            double? temperature = forecastData.Daily.Temperature2mMax?.FirstOrDefault();

            result.Temperature = temperature;
            result.WeatherDescription = GetWeatherDescription(weatherCode);
            result.RecommendedCategory = GetRecommendedCategory(weatherCode);
            result.Recommendation = $"Recommended category for current conditions: {result.RecommendedCategory}";
            result.Success = true;
            result.Message = "Weather recommendation loaded successfully.";

            return result;
        }

        private string GetWeatherDescription(int code)
        {
            return code switch
            {
                0 => "Clear sky",
                1 => "Mainly clear",
                2 => "Partly cloudy",
                3 => "Overcast",
                45 or 48 => "Fog",
                51 or 53 or 55 => "Drizzle",
                61 or 63 or 65 => "Rain",
                71 or 73 or 75 => "Snow",
                80 or 81 or 82 => "Rain showers",
                95 => "Thunderstorm",
                _ => "Unknown weather"
            };
        }

        private string GetRecommendedCategory(int code)
        {
            if (code is 61 or 63 or 65 or 80 or 81 or 82 or 95)
                return "SUV";

            if (code is 71 or 73 or 75)
                return "SUV";

            if (code is 0 or 1)
                return "Economy";

            return "Standard";
        }
    }
}