using EventMasterService.Application.Interfaces;
using EventMasterService.core.DTOS;
using EventMasterService.Core.DTOS;
using EventMasterService.Service.Interface;
using System;
using System.Collections.Generic;
using System.Text;

namespace EventMasterService.Service.Service
{
    public class agencymasterService : IagencymasterService
    {
        private readonly IagencymasterRepository _agencymasterRepository;
    
        public agencymasterService(IagencymasterRepository loginRepository)
        {
            _agencymasterRepository = loginRepository;
        }

        public int Delete(DeleteDTO delentity)
        {
            return _agencymasterRepository.Delete(delentity);
        }

        public agencymasterDTO GetById(Guid Id)
        {
            return _agencymasterRepository.GetById(Id);
        }

        public IEnumerable<agencymasterlist> GetAllList()
        {
            return _agencymasterRepository.GetAllList();
        }

        public int SaveData(agencymasterDTO entity)
        {
            return _agencymasterRepository.SaveData(entity);
        }
    }
}
