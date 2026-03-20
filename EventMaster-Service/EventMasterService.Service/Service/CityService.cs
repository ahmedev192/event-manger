using EventMasterService.Application.Interfaces;
using EventMasterService.core.DTOS;
using EventMasterService.Core.DTOS;
using EventMasterService.Service.Interface;
using System;
using System.Collections.Generic;
using System.Text;

namespace EventMasterService.Service.Service
{
    public class CityService : ICityService
    {
        private readonly ICityRepository _CityRepository;
    
        public CityService(ICityRepository loginRepository)
        {
            _CityRepository = loginRepository;
        }

        public int Delete(DeleteDTO delentity)
        {
            return _CityRepository.Delete(delentity);
        }

        public citymasterDTO GetById(Guid Id)
        {
            return _CityRepository.GetById(Id);
        }

        public IEnumerable<citymasterlist> GetAllList()
        {
            return _CityRepository.GetAllList();
        }

        public int SaveData(citymasterDTO entity)
        {
            return _CityRepository.SaveData(entity);
        }
    }
}
