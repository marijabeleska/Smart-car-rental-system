using SmartCarRental.Domain.Identity;

namespace SmartCarRental.Repository.Interface
{
    public interface IUserRepository
    {
        SmartCarRentalApplicationUser GetUserById(string id);
    }
}