using SmartCarRental.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace SmartCarRental.Domain.DomainModels
{
    public class Car : BaseEntity
    {
        [Required(ErrorMessage = "Brand is required.")]
        [Display(Name = "Brand")]
        public string? Brand { get; set; }

        [Required(ErrorMessage = "Model is required.")]
        [Display(Name = "Model")]
        public string? Model { get; set; }

        [Required(ErrorMessage = "Year is required.")]
        [Range(2000, 2100, ErrorMessage = "Year must be between 2000 and 2100.")]
        [Display(Name = "Year")]
        public int Year { get; set; }

        [Required(ErrorMessage = "Price per day is required.")]
        [Range(1, 1000000, ErrorMessage = "Price per day must be positive value")]
        [Display(Name = "Price Per Day")]
        public double PricePerDay { get; set; }

        [Required(ErrorMessage = "Fuel type is required.")]
        [Display(Name = "Fuel Type")]
        public FuelType FuelType { get; set; }

        [Required(ErrorMessage = "Transmission type is required.")]
        [Display(Name = "Transmission Type")]
        public TransmissionType TransmissionType { get; set; }

        [Required(ErrorMessage = "Number of seats is required.")]
        [Range(1, 15, ErrorMessage = "Seats must be between 1 and 10.")]
        [Display(Name = "Seats")]
        public int Seats { get; set; }

        [Required(ErrorMessage = "Vehicle category is required.")]
        [Display(Name = "Vehicle Category")]
        public VehicleCategory VehicleCategory { get; set; }

        [Display(Name = "Available")]
        public bool IsAvailable { get; set; } = true;

        [Url(ErrorMessage = "Please enter a valid image URL.")]
        [Display(Name = "Image URL")]
        public string? ImageUrl { get; set; }

        [Required(ErrorMessage = "Location is required.")]
        [Display(Name = "Location")]
        public Guid? LocationId { get; set; }

        public virtual Location? Location { get; set; }

        public virtual ICollection<Rental>? Rentals { get; set; }
    }
}