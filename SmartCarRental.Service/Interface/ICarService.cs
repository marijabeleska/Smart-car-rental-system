using SmartCarRental.Domain.DomainModels;
using SmartCarRental.Domain.DTOs;

namespace SmartCarRental.Service.Interface
{
    public interface ICarService
    {
        List<Car> GetAll();
        Car? GetById(Guid id);
        Car Insert(Car car);
        Car Update(Car car);
        Car DeleteById(Guid id);

        RentCarDTO GetSelectedCarForRent(Guid id);
        List<Car> GetCarsByCategory(string category);
    }
}