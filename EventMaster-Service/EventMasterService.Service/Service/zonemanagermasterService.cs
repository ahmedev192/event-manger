using EventMasterService.Application.Interfaces;
using EventMasterService.core.DTOS;
using EventMasterService.Core.DTOS;
using EventMasterService.Service.Interface;
using System;
using System.Collections.Generic;
using System.Text;

namespace EventMasterService.Service.Service
{
    public class zonemanagermasterService : IzonemanagermasterService
    {
        private readonly IzonemanagermasterRepository _zonemanagermasterRepository;
    
        public zonemanagermasterService(IzonemanagermasterRepository loginRepository)
        {
            _zonemanagermasterRepository = loginRepository;
        }

        public int Delete(DeleteDTO delentity)
        {
            return _zonemanagermasterRepository.Delete(delentity);
        }

        public zonemanagermasterDTO GetById(Guid Id)
        {
            return _zonemanagermasterRepository.GetById(Id);
        }

        public IEnumerable<zonemanagermasterlist> GetAllList()
        {
            return _zonemanagermasterRepository.GetAllList();
        }

        public int SaveData(zonemanagermasterDTO entity)
        {
            return _zonemanagermasterRepository.SaveData(entity);
        }
    }
}
