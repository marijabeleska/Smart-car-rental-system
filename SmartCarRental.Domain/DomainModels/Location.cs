using System.ComponentModel.DataAnnotations;

namespace SmartCarRental.Domain.DomainModels
{
    public class Location : BaseEntity
    {
        [Required(ErrorMessage = "Location name is required.")]
        [Display(Name = "Location Name")]
        public string? Name { get; set; }

        [Required(ErrorMessage = "City is required.")]
        [Display(Name = "City")]
        public string? City { get; set; }

        [Required(ErrorMessage = "Address is required.")]
        [Display(Name = "Address")]
        public string? Address { get; set; }

        public virtual ICollection<Car>? Cars { get; set; }
    }
}