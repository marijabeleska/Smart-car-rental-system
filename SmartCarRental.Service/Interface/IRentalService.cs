using SmartCarRental.Domain.DomainModels;
using SmartCarRental.Domain.DTOs;

namespace SmartCarRental.Service.Interface
{
    public interface IRentalService
    {
        List<Rental> GetAll();
        Rental? GetById(Guid id);
        List<Rental> GetRentalsByUserId(string userId);

        Rental Insert(Rental rental);
        Rental Update(Rental rental);
        Rental DeleteById(Guid id);

        ServiceResultDto RentCar(Guid carId, string userId, DateTime startDate, DateTime endDate);
        ServiceResultDto ReturnCar(ReturnCarDTO model);
    }
}