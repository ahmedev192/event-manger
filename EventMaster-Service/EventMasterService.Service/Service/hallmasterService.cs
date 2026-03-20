using EventMasterService.Application.Interfaces;
using EventMasterService.core.DTOS;
using EventMasterService.Core.DTOS;
using EventMasterService.Service.Interface;
using System;
using System.Collections.Generic;
using System.Text;

namespace EventMasterService.Service.Service
{
    public class hallmasterService : IhallmasterService
    {
        private readonly IhallmasterRepository _hallmasterRepository;
    
        public hallmasterService(IhallmasterRepository loginRepository)
        {
            _hallmasterRepository = loginRepository;
        }

        public int Delete(DeleteDTO delentity)
        {
            return _hallmasterRepository.Delete(delentity);
        }

        public hallmasterDTO GetById(Guid Id)
        {
            return _hallmasterRepository.GetById(Id);
        }

        public IEnumerable<hallmasterlist> GetAllList()
        {
            return _hallmasterRepository.GetAllList();
        }

        public int SaveData(hallmasterDTO entity)
        {
            return _hallmasterRepository.SaveData(entity);
        }
    }
}
