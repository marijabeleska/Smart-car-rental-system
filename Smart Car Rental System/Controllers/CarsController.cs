using Microsoft.AspNetCore.Mvc;
using SmartCarRental.Domain.DomainModels;
using SmartCarRental.Domain.DTOs;
using SmartCarRental.Service.Implementation;
using SmartCarRental.Service.Interface;

namespace Smart_Car_Rental_System.Controllers
{
    public class CarsController : Controller
    {
        private readonly ICarService _carService;
        private readonly ILocationService _locationService;
        private readonly IWeatherService _weatherService;

        public CarsController(ICarService carService, ILocationService locationService, IWeatherService weatherService)
        {
            _carService = carService;
            _locationService = locationService;
            _weatherService = weatherService;
        }

        public IActionResult Index()
        {
            return View(_carService.GetAll());
        }

        public IActionResult Details(Guid id)
        {
            var car = _carService.GetById(id);
            if (car == null)
            {
                return NotFound();
            }

            return View(car);
        }

        public IActionResult Create()
        {
            ViewBag.Locations = _locationService.GetAll();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create([Bind("Brand,Model,Year,PricePerDay,FuelType,TransmissionType,Seats,VehicleCategory,ImageUrl,LocationId")] Car car)
        {
            if (ModelState.IsValid)
            {
                _carService.Insert(car);
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Locations = _locationService.GetAll();
            return View(car);
        }

        public IActionResult Edit(Guid id)
        {
            var car = _carService.GetById(id);
            if (car == null)
            {
                return NotFound();
            }

            ViewBag.Locations = _locationService.GetAll();
            return View(car);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Guid id, [Bind("Id,Brand,Model,Year,PricePerDay,FuelType,TransmissionType,Seats,VehicleCategory,IsAvailable,ImageUrl,LocationId")] Car car)
        {
            if (id != car.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                _carService.Update(car);
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Locations = _locationService.GetAll();
            return View(car);
        }

        public IActionResult Delete(Guid id)
        {
            var car = _carService.GetById(id);
            if (car == null)
            {
                return NotFound();
            }

            return View(car);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(Guid id)
        {
            _carService.DeleteById(id);
            return RedirectToAction(nameof(Index));
        }

        public IActionResult RentCar(Guid id)
        {
            RentCarDTO model = _carService.GetSelectedCarForRent(id);
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> WeatherRecommendation(Guid carId, DateTime date)
        {
            var car = _carService.GetById(carId);

            if (car == null)
            {
                TempData["ErrorMessage"] = "Car not found.";
                return RedirectToAction(nameof(Index));
            }

            if (car.Location == null || string.IsNullOrWhiteSpace(car.Location.City))
            {
                TempData["ErrorMessage"] = "This car does not have a valid location city for weather lookup.";
                return RedirectToAction(nameof(RentCar), new { id = carId });
            }

            var result = await _weatherService.GetRecommendationAsync(
                car.Id,
                $"{car.Brand} {car.Model}",
                car.Location.City,
                date);

            if (result.Success)
            {
                result.SuggestedCars = _carService
                    .GetCarsByCategory(result.RecommendedCategory)
                    .Where(c => c.Id != car.Id)
                    .ToList();
            }
            return View(result);
        }
    }
}