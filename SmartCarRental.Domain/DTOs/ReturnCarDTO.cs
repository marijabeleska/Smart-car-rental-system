using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartCarRental.Domain.DTOs
{
    public class ReturnCarDTO
    {
        public Guid RentalId { get; set; }
        public DateTime ReturnDate { get; set; }
        public string? Notes { get; set; }
        
    }
}
