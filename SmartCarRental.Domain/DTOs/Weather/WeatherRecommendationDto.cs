using SmartCarRental.Domain.DomainModels;

namespace SmartCarRental.Domain.DTOs
{
    public class WeatherRecommendationDto
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;

        public Guid CarId { get; set; }
        public string CarName { get; set; } = string.Empty;

        public string LocationName { get; set; } = string.Empty;
        public DateTime SelectedDate { get; set; }

        public double? Temperature { get; set; }
        public string WeatherDescription { get; set; } = string.Empty;
        public string Recommendation { get; set; } = string.Empty;
        public string RecommendedCategory { get; set; } = string.Empty;
        public List<Car> SuggestedCars { get; set; } = new();
    }
}