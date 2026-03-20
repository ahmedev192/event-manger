using EventMasterService.Application.Interfaces;
using EventMasterService.core.DTOS;
using EventMasterService.Core.DTOS;
using EventMasterService.Service.Interface;
using System;
using System.Collections.Generic;
using System.Text;

namespace EventMasterService.Service.Service
{
    public class clientmasterService : IclientmasterService
    {
        private readonly IclientmasterRepository _clientmasterRepository;
    
        public clientmasterService(IclientmasterRepository loginRepository)
        {
            _clientmasterRepository = loginRepository;
        }

        public int Delete(DeleteDTO delentity)
        {
            return _clientmasterRepository.Delete(delentity);
        }

        public clientmasterDTO GetById(Guid Id)
        {
            return _clientmasterRepository.GetById(Id);
        }

        public IEnumerable<clientmasterlist> GetAllList()
        {
            return _clientmasterRepository.GetAllList();
        }

        public int SaveData(clientmasterDTO entity)
        {
            return _clientmasterRepository.SaveData(entity);
        }
    }
}
