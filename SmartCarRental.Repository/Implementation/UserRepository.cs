using Microsoft.EntityFrameworkCore;
using SmartCarRental.Domain.Identity;
using SmartCarRental.Repository.Interface;

namespace SmartCarRental.Repository.Implementation
{
    public class UserRepository : IUserRepository
    {
        private readonly ApplicationDbContext _context;
        private readonly DbSet<SmartCarRentalApplicationUser> entities;

        public UserRepository(ApplicationDbContext context)
        {
            _context = context;
            entities = _context.Set<SmartCarRentalApplicationUser>();
        }

        public SmartCarRentalApplicationUser GetUserById(string id)
        {
            return entities.FirstOrDefault(x => x.Id == id);
        }
    }
}
