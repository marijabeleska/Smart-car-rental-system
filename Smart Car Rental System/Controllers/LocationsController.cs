using Microsoft.AspNetCore.Mvc;
using SmartCarRental.Domain.DomainModels;
using SmartCarRental.Service.Interface;

namespace Smart_Car_Rental_System.Controllers
{
    public class LocationsController : Controller
    {
        private readonly ILocationService _locationService;

        public LocationsController(ILocationService locationService)
        {
            _locationService = locationService;
        }

        public IActionResult Index()
        {
            return View(_locationService.GetAll());
        }

        public IActionResult Details(Guid id)
        {
            var location = _locationService.GetById(id);
            if (location == null)
            {
                return NotFound();
            }

            return View(location);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create([Bind("Name,City,Address")] Location location)
        {
            if (ModelState.IsValid)
            {
                _locationService.Insert(location);
                return RedirectToAction(nameof(Index));
            }

            return View(location);
        }

        public IActionResult Edit(Guid id)
        {
            var location = _locationService.GetById(id);
            if (location == null)
            {
                return NotFound();
            }

            return View(location);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Guid id, [Bind("Id,Name,City,Address")] Location location)
        {
            if (id != location.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                _locationService.Update(location);
                return RedirectToAction(nameof(Index));
            }

            return View(location);
        }

        public IActionResult Delete(Guid id)
        {
            var location = _locationService.GetById(id);
            if (location == null)
            {
                return NotFound();
            }

            return View(location);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(Guid id)
        {
            _locationService.DeleteById(id);
            return RedirectToAction(nameof(Index));
        }
    }
}