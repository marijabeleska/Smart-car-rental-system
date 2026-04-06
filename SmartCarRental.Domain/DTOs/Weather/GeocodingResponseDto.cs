using System.Text.Json.Serialization;

namespace SmartCarRental.Domain.DTOs
{
    public class GeocodingResponseDto
    {
        [JsonPropertyName("results")]
        public List<GeocodingResultDto>? Results { get; set; }
    }

    public class GeocodingResultDto
    {
        [JsonPropertyName("name")]
        public string? Name { get; set; }

        [JsonPropertyName("latitude")]
        public double Latitude { get; set; }

        [JsonPropertyName("longitude")]
        public double Longitude { get; set; }

        [JsonPropertyName("country")]
        public string? Country { get; set; }
    }
}