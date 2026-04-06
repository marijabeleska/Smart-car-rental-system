using SmartCarRental.Domain.DTOs;

namespace SmartCarRental.Service.Interface
{
    public interface IWeatherService
    {
        Task<WeatherRecommendationDto> GetRecommendationAsync(Guid carId, string carName, string city, DateTime date);
    }
}