using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartCarRental.Domain.DTOs;
using SmartCarRental.Service.Interface;
using System.Security.Claims;

namespace Smart_Car_Rental_System.Controllers
{
    [Authorize]
    public class RentalsController : Controller
    {
        private readonly IRentalService _rentalService;

        public RentalsController(IRentalService rentalService)
        {
            _rentalService = rentalService;
        }

        public IActionResult Index()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (userId == null)
            {
                return Challenge();
            }

            var rentals = _rentalService.GetRentalsByUserId(userId);
            return View(rentals);
        }

        public IActionResult Details(Guid id)
        {
            var rental = _rentalService.GetById(id);
            if (rental == null)
            {
                return NotFound();
            }

            return View(rental);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult RentCar(RentCarDTO model)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (userId == null)
            {
                return Challenge();
            }

            var result = _rentalService.RentCar(
                model.SelectedCarId,
                userId,
                model.RentStartDate,
                model.RentEndDate);

            if (!result.Success)
            {
                TempData["ErrorMessage"] = result.Message;
                return RedirectToAction("Details", "Cars", new { id = model.SelectedCarId });
            }

            TempData["SuccessMessage"] = result.Message;
            return RedirectToAction(nameof(Index));
        }

        public IActionResult ReturnCar(Guid id)
        {
            var rental = _rentalService.GetById(id);
            if (rental == null)
            {
                return NotFound();
            }

            var model = new ReturnCarDTO
            {
                RentalId = rental.Id,
                ReturnDate = DateTime.Now,
                Notes = ""
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ReturnCar(ReturnCarDTO model)
        {
            var result = _rentalService.ReturnCar(model);

            if (!result.Success)
            {
                TempData["ErrorMessage"] = result.Message;
                return RedirectToAction(nameof(Index));
            }

            TempData["SuccessMessage"] = result.Message;
            return RedirectToAction(nameof(Index));
        }
    }
}