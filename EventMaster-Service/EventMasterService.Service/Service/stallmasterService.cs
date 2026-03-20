using EventMasterService.Application.Interfaces;
using EventMasterService.core.DTOS;
using EventMasterService.Core.DTOS;
using EventMasterService.Service.Interface;
using System;
using System.Collections.Generic;
using System.Text;

namespace EventMasterService.Service.Service
{
    public class stallmasterService : IstallmasterService
    {
        private readonly IstallmasterRepository _stallmasterRepository;
    
        public stallmasterService(IstallmasterRepository loginRepository)
        {
            _stallmasterRepository = loginRepository;
        }

        public int Delete(DeleteDTO delentity)
        {
            return _stallmasterRepository.Delete(delentity);
        }

        public stallmasterDTO GetById(Guid Id)
        {
            return _stallmasterRepository.GetById(Id);
        }

        public IEnumerable<stallmasterlist> GetAllList()
        {
            return _stallmasterRepository.GetAllList();
        }
        
        public IEnumerable<stallmasterlist> GetStallByEvent(Guid id, Guid bookingid)
        {
            return _stallmasterRepository.GetStallByEvent(id, bookingid);
        }

        public int SaveData(stallmasterDTO entity)
        {
            return _stallmasterRepository.SaveData(entity);
        }
    }
}
