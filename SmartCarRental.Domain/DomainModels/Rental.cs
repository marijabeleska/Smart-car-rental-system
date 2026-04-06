using SmartCarRental.Domain.Enums;
using SmartCarRental.Domain.Identity;
using System.ComponentModel.DataAnnotations;

namespace SmartCarRental.Domain.DomainModels
{
    public class Rental : BaseEntity
    {
        [Required]
        public Guid CarId { get; set; }
        public virtual Car? Car { get; set; }

        public string? OwnerId { get; set; }
        public virtual SmartCarRentalApplicationUser? Owner { get; set; }

        [Required(ErrorMessage = "Start date is required.")]
        [Display(Name = "Rent Start Date")]
        public DateTime RentStartDate { get; set; }

        [Required(ErrorMessage = "End date is required.")]
        [Display(Name = "Rent End Date")]
        public DateTime RentEndDate { get; set; }

        [Required]
        [Range(0, 1000000, ErrorMessage = "Total price must be a positive value.")]
        [Display(Name = "Total Price")]
        public double TotalPrice { get; set; }

        [Required]
        [Display(Name = "Rental Status")]
        public RentalStatus Status { get; set; }

        public virtual ReturnRecord? ReturnRecord { get; set; }
    }
}