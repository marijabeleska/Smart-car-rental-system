using System.Text.Json.Serialization;

namespace SmartCarRental.Domain.DTOs
{
    public class WeatherForecastResponseDto
    {
        [JsonPropertyName("daily")]
        public DailyWeatherDto? Daily { get; set; }
    }

    public class DailyWeatherDto
    {
        [JsonPropertyName("time")]
        public List<string>? Time { get; set; }

        [JsonPropertyName("weather_code")]
        public List<int>? WeatherCode { get; set; }

        [JsonPropertyName("temperature_2m_max")]
        public List<double>? Temperature2mMax { get; set; }
    }
}