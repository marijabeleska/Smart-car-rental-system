using SmartCarRental.Domain.DomainModels;

namespace SmartCarRental.Service.Interface
{
    public interface IReturnRecordService
    {
        List<ReturnRecord> GetAll();
        ReturnRecord? GetById(Guid id);
        ReturnRecord Insert(ReturnRecord record);
        ReturnRecord Update(ReturnRecord record);
        ReturnRecord DeleteById(Guid id);
    }
}