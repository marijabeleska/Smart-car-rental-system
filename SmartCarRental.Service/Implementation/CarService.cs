using Microsoft.EntityFrameworkCore;
using SmartCarRental.Domain.DomainModels;
using SmartCarRental.Domain.DTOs;
using SmartCarRental.Domain.Enums;
using SmartCarRental.Repository.Interface;
using SmartCarRental.Service.Interface;

namespace SmartCarRental.Service.Implementation
{
    public class CarService : ICarService
    {
        private readonly IRepository<Car> _carRepository;

        public CarService(IRepository<Car> carRepository)
        {
            _carRepository = carRepository;
        }

        public List<Car> GetAll()
        {
            return _carRepository.GetAll(
                selector: x => x,
                include: x => x.Include(c => c.Location))
                .ToList();
        }

        public Car? GetById(Guid id)
        {
            return _carRepository.Get(
                selector: x => x,
                predicate: x => x.Id.Equals(id),
                include: x => x.Include(c => c.Location));
        }

        public Car Insert(Car car)
        {
            car.Id = Guid.NewGuid();
            car.IsAvailable = true;
            return _carRepository.Insert(car);
        }

        public Car Update(Car car)
        {
            return _carRepository.Update(car);
        }

        public Car DeleteById(Guid id)
        {
            var car = GetById(id);

            if (car == null)
            {
                throw new Exception("Car not found");
            }

            _carRepository.Delete(car);
            return car;
        }

        public RentCarDTO GetSelectedCarForRent(Guid id)
        {
            var selectedCar = GetById(id);

            if (selectedCar == null)
            {
                throw new Exception("Car not found");
            }

            return new RentCarDTO
            {
                SelectedCarId = selectedCar.Id,
                SelectedCarName = $"{selectedCar.Brand} {selectedCar.Model}",
                RentStartDate = DateTime.Now,
                RentEndDate = DateTime.Now.AddDays(1)
            };
        }
        public List<Car> GetCarsByCategory(string category)
        {
            if (!Enum.TryParse<VehicleCategory>(category, out var parsedCategory))
            {
                return new List<Car>();
            }

            return _carRepository.GetAll(
                selector: x => x,
                predicate: x => x.VehicleCategory == parsedCategory,
                include: x => x.Include(c => c.Location))
                .ToList();
        }
    }
}