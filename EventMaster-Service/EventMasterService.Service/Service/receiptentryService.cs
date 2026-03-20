
using EventMasterService.Application.Interfaces;
using EventMasterService.core.DTOS;
using EventMasterService.Core.DTOS;
using EventMasterService.Service.Interface;
using System;
using System.Collections.Generic;
using System.Text;

namespace EventMasterService.Service.Service
{
    public class receiptentryService : IreceiptentryService
    {
        private readonly IreceiptentryRepository _receiptentryRepository;
    
        public receiptentryService(IreceiptentryRepository loginRepository)
        {
            _receiptentryRepository = loginRepository;
        }

        public int Delete(DeleteDTO delentity)
        {
            return _receiptentryRepository.Delete(delentity);
        }

        public receiptentryDTO GetById(Guid Id)
        {
            return _receiptentryRepository.GetById(Id);
        }

        public IEnumerable<receiptentrylist> GetAllListdatewise(DateTime fromdate, DateTime todate)
        {
            return _receiptentryRepository.GetAllListdatewise(fromdate, todate);
        }
        
        public IEnumerable<stallbookinglist> GetAllPendRecList()
        {
            return _receiptentryRepository.GetAllPendRecList();
        }

        public int SaveData(receiptentryDTO entity)
        {
            return _receiptentryRepository.SaveData(entity);
        }
    }
}
