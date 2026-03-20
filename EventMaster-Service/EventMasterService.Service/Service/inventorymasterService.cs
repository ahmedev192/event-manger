using EventMasterService.Application.Interfaces;
using EventMasterService.core.DTOS;
using EventMasterService.Core.DTOS;
using EventMasterService.Service.Interface;
using System;
using System.Collections.Generic;
using System.Text;

namespace EventMasterService.Service.Service
{
    public class inventorymasterService : IinventorymasterService
    {
        private readonly IinventorymasterRepository _inventorymasterRepository;
    
        public inventorymasterService(IinventorymasterRepository loginRepository)
        {
            _inventorymasterRepository = loginRepository;
        }

        public int Delete(DeleteDTO delentity)
        {
            return _inventorymasterRepository.Delete(delentity);
        }

        public inventorymasterDTO GetById(Guid Id)
        {
            return _inventorymasterRepository.GetById(Id);
        }

        public IEnumerable<inventorymasterlist> GetAllList()
        {
            return _inventorymasterRepository.GetAllList();
        }

        public int SaveData(inventorymasterDTO entity)
        {
            return _inventorymasterRepository.SaveData(entity);
        }
    }
}
