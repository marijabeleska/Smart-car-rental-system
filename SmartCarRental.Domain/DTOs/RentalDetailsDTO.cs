using SmartCarRental.Domain.DomainModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartCarRental.Domain.DTOs
{
    public class RentalDetailsDTO
    {
        public List<Rental>? Rentals { get; set; }
        public double TotalSpent { get; set; }
    }
}
