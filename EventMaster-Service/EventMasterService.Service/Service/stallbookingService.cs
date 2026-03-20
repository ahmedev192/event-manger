using EventMasterService.Application.Interfaces;
using EventMasterService.core.DTOS;
using EventMasterService.Core.DTOS;
using EventMasterService.Service.Interface;
using System;
using System.Collections.Generic;
using System.Text;

namespace EventMasterService.Service.Service
{
    public class stallbookingService : IstallbookingService
    {
        private readonly IstallbookingRepository _stallbookingRepository;
    
        public stallbookingService(IstallbookingRepository loginRepository)
        {
            _stallbookingRepository = loginRepository;
        }

        public int Delete(DeleteDTO delentity)
        {
            return _stallbookingRepository.Delete(delentity);
        }

        public stallbookingDTO GetById(Guid Id)
        {
            return _stallbookingRepository.GetById(Id);
        }

        public IEnumerable<stallbookinglist> GetAllList()
        {
            return _stallbookingRepository.GetAllList();
        }
        
        public IEnumerable<stallbookinglist> GetAllListdatewise(DateTime fromdate, DateTime todate)
        {
            return _stallbookingRepository.GetAllListdatewise(fromdate, todate);
        }

        public int SaveData(stallbookingDTO entity)
        {
            return _stallbookingRepository.SaveData(entity);
        }
    }
}
