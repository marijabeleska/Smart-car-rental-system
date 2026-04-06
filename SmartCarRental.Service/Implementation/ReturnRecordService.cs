using SmartCarRental.Domain.DomainModels;
using SmartCarRental.Repository.Interface;
using SmartCarRental.Service.Interface;

namespace SmartCarRental.Service.Implementation
{
    public class ReturnRecordService : IReturnRecordService
    {
        private readonly IRepository<ReturnRecord> _returnRecordRepository;

        public ReturnRecordService(IRepository<ReturnRecord> returnRecordRepository)
        {
            _returnRecordRepository = returnRecordRepository;
        }

        public List<ReturnRecord> GetAll()
        {
            return _returnRecordRepository.GetAll(selector: x => x).ToList();
        }

        public ReturnRecord? GetById(Guid id)
        {
            return _returnRecordRepository.Get(
                selector: x => x,
                predicate: x => x.Id.Equals(id));
        }

        public ReturnRecord Insert(ReturnRecord record)
        {
            record.Id = Guid.NewGuid();
            return _returnRecordRepository.Insert(record);
        }

        public ReturnRecord Update(ReturnRecord record)
        {
            return _returnRecordRepository.Update(record);
        }

        public ReturnRecord DeleteById(Guid id)
        {
            var record = GetById(id);

            if (record == null)
            {
                throw new Exception("Return record not found");
            }

            _returnRecordRepository.Delete(record);
            return record;
        }
    }
}