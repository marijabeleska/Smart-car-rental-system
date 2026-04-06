using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartCarRental.Domain.DTOs
{
    public class RentCarDTO
    {
        public Guid SelectedCarId { get; set; }

        [Display(Name = "Car")]
        public string? SelectedCarName { get; set; }
        [Display(Name = "Start Date")]
        public DateTime RentStartDate { get; set; }
        [Display(Name = "End Date")]
        public DateTime RentEndDate { get; set; }
    }
}
