using EventMasterService.Application.Interfaces;
using EventMasterService.core.DTOS;
using EventMasterService.Core.DTOS;
using EventMasterService.Service.Interface;
using System;
using System.Collections.Generic;

namespace EventMasterService.Service.Service
{
    public class CountryService : ICountryService
    {
        private readonly ICountryRepository _CountryRepository;

        public CountryService(ICountryRepository loginRepository)
        {
            _CountryRepository = loginRepository;
        }

        public int Delete(DeleteDTO delentity)
        {
            return _CountryRepository.Delete(delentity);
        }

        public countrymasterDTO GetById(Guid Id)
        {
            return _CountryRepository.GetById(Id);
        }

        public IEnumerable<countrymasterlist> GetAllList()
        {
            return _CountryRepository.GetAllList();
        }

        public int SaveData(countrymasterDTO entity)
        {
            return _CountryRepository.SaveData(entity);
        }

    }
}
