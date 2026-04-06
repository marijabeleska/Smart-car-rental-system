using SmartCarRental.Domain.DomainModels;
using SmartCarRental.Repository.Interface;
using SmartCarRental.Service.Interface;

namespace SmartCarRental.Service.Implementation
{
    public class LocationService : ILocationService
    {
        private readonly IRepository<Location> _locationRepository;

        public LocationService(IRepository<Location> locationRepository)
        {
            _locationRepository = locationRepository;
        }

        public List<Location> GetAll()
        {
            return _locationRepository.GetAll(selector: x => x).ToList();
        }

        public Location? GetById(Guid id)
        {
            return _locationRepository.Get(
                selector: x => x,
                predicate: x => x.Id.Equals(id));
        }

        public Location Insert(Location location)
        {
            location.Id = Guid.NewGuid();
            return _locationRepository.Insert(location);
        }

        public Location Update(Location location)
        {
            return _locationRepository.Update(location);
        }

        public Location DeleteById(Guid id)
        {
            var location = GetById(id);

            if (location == null)
            {
                throw new Exception("Location not found");
            }

            _locationRepository.Delete(location);
            return location;
        }
    }
}