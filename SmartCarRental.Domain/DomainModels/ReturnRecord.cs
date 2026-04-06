using System.ComponentModel.DataAnnotations;

namespace SmartCarRental.Domain.DomainModels
{
    public class ReturnRecord : BaseEntity
    {
        [Required]
        public Guid RentalId { get; set; }
        public virtual Rental? Rental { get; set; }

        [Required(ErrorMessage = "Return date is required.")]
        [Display(Name = "Return Date")]
        public DateTime ReturnDate { get; set; }

        [Display(Name = "Notes")]
        public string? Notes { get; set; }

        [Range(0, 100000, ErrorMessage = "Extra charge cannot be negative.")]
        [Display(Name = "Extra Charge")]
        public double? ExtraCharge { get; set; }
    }
}