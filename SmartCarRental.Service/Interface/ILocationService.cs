using SmartCarRental.Domain.DomainModels;

namespace SmartCarRental.Service.Interface
{
    public interface ILocationService
    {
        List<Location> GetAll();
        Location? GetById(Guid id);
        Location Insert(Location location);
        Location Update(Location location);
        Location DeleteById(Guid id);
    }
}