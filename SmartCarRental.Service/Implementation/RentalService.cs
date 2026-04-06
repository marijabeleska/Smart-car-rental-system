using Microsoft.EntityFrameworkCore;
using SmartCarRental.Domain.DomainModels;
using SmartCarRental.Domain.DTOs;
using SmartCarRental.Domain.Enums;
using SmartCarRental.Repository.Interface;
using SmartCarRental.Service.Interface;

namespace SmartCarRental.Service.Implementation
{
    public class RentalService : IRentalService
    {
        private readonly IRepository<Rental> _rentalRepository;
        private readonly IRepository<Car> _carRepository;
        private readonly IRepository<ReturnRecord> _returnRecordRepository;
        private readonly IUserRepository _userRepository;

        public RentalService(
            IRepository<Rental> rentalRepository,
            IRepository<Car> carRepository,
            IRepository<ReturnRecord> returnRecordRepository,
            IUserRepository userRepository)
        {
            _rentalRepository = rentalRepository;
            _carRepository = carRepository;
            _returnRecordRepository = returnRecordRepository;
            _userRepository = userRepository;
        }

        public List<Rental> GetAll()
        {
            return _rentalRepository.GetAll(
                selector: x => x,
                include: x => x.Include(z => z.Car)
                               .Include(z => z.Owner)
                               .Include(z => z.ReturnRecord))
                .ToList();
        }

        public Rental? GetById(Guid id)
        {
            return _rentalRepository.Get(
                selector: x => x,
                predicate: x => x.Id.Equals(id),
                include: x => x.Include(z => z.Car)
                               .Include(z => z.Owner)
                               .Include(z => z.ReturnRecord));
        }

        public List<Rental> GetRentalsByUserId(string userId)
        {
            return _rentalRepository.GetAll(
                selector: x => x,
                predicate: x => x.OwnerId == userId,
                include: x => x.Include(z => z.Car)
                               .Include(z => z.ReturnRecord))
                .ToList();
        }

        public Rental Insert(Rental rental)
        {
            rental.Id = Guid.NewGuid();
            return _rentalRepository.Insert(rental);
        }

        public Rental Update(Rental rental)
        {
            return _rentalRepository.Update(rental);
        }

        public Rental DeleteById(Guid id)
        {
            var rental = GetById(id);

            if (rental == null)
            {
                return null!;
            }

            _rentalRepository.Delete(rental);
            return rental;
        }

        public ServiceResultDto RentCar(Guid carId, string userId, DateTime startDate, DateTime endDate)
        {
            var car = _carRepository.Get(
                selector: x => x,
                predicate: x => x.Id.Equals(carId));

            if (car == null)
            {
                return new ServiceResultDto
                {
                    Success = false,
                    Message = "Car not found."
                };
            }

            if (endDate <= startDate)
            {
                return new ServiceResultDto
                {
                    Success = false,
                    Message = "End date must be after start date."
                };
            }

            var user = _userRepository.GetUserById(userId);

            if (user == null)
            {
                return new ServiceResultDto
                {
                    Success = false,
                    Message = "User not found."
                };
            }

            bool hasOverlappingRental = _rentalRepository.GetAll(
                selector: x => x,
                predicate: x => x.CarId == carId &&
                                 x.Status == RentalStatus.Active &&
                                 startDate < x.RentEndDate &&
                                 endDate > x.RentStartDate)
                .Any();

            if (hasOverlappingRental)
            {
                return new ServiceResultDto
                {
                    Success = false,
                    Message = "This car is already rented for the selected dates."
                };
            }

            var numberOfDays = (endDate.Date - startDate.Date).Days;
            if (numberOfDays == 0)
            {
                numberOfDays = 1;
            }

            var totalPrice = numberOfDays * car.PricePerDay;

            var rental = new Rental
            {
                Id = Guid.NewGuid(),
                CarId = car.Id,
                Car = car,
                OwnerId = user.Id,
                Owner = user,
                RentStartDate = startDate,
                RentEndDate = endDate,
                TotalPrice = totalPrice,
                Status = RentalStatus.Active
            };

            _rentalRepository.Insert(rental);

            return new ServiceResultDto
            {
                Success = true,
                Message = "Car rented successfully."
            };
        }

        public ServiceResultDto ReturnCar(ReturnCarDTO model)
        {
            var rental = _rentalRepository.Get(
                selector: x => x,
                predicate: x => x.Id.Equals(model.RentalId),
                include: x => x.Include(z => z.Car)
                               .Include(z => z.ReturnRecord));

            if (rental == null)
            {
                return new ServiceResultDto
                {
                    Success = false,
                    Message = "Rental not found."
                };
            }

            if (rental.Status == RentalStatus.Completed)
            {
                return new ServiceResultDto
                {
                    Success = false,
                    Message = "This rental is already completed."
                };
            }

            if (rental.Car == null)
            {
                return new ServiceResultDto
                {
                    Success = false,
                    Message = "Car data not found for this rental."
                };
            }

            if (model.ReturnDate < rental.RentStartDate)
            {
                return new ServiceResultDto
                {
                    Success = false,
                    Message = "Return date cannot be before the rental start date."
                };
            }

            double extraCharge = 0;

            if (model.ReturnDate > rental.RentEndDate)
            {
                var lateDuration = model.ReturnDate - rental.RentEndDate;

                var lateDays = (int)Math.Ceiling(lateDuration.TotalDays);
                if (lateDays < 1)
                {
                    lateDays = 1;
                }

                extraCharge = lateDays * rental.Car.PricePerDay;
            }

            var returnRecord = new ReturnRecord
            {
                Id = Guid.NewGuid(),
                RentalId = rental.Id,
                Rental = rental,
                ReturnDate = model.ReturnDate,
                Notes = model.Notes,
                ExtraCharge = extraCharge
            };

            _returnRecordRepository.Insert(returnRecord);

            rental.Status = RentalStatus.Completed;
            rental.ReturnRecord = returnRecord;
            _rentalRepository.Update(rental);

            if (extraCharge > 0)
            {
                return new ServiceResultDto
                {
                    Success = true,
                    Message = $"Car returned successfully. Late return extra charge: {extraCharge:0.00}"
                };
            }

            return new ServiceResultDto
            {
                Success = true,
                Message = "Car returned successfully. No extra charge was applied."
            };
        }
    }
}