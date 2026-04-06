using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using SmartCarRental.Domain.DomainModels;

namespace SmartCarRental.Domain.Identity
{
    public class SmartCarRentalApplicationUser : IdentityUser
    {
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Address { get; set; }

        public virtual ICollection<Rental>? Rentals { get; set; }
    }
}
