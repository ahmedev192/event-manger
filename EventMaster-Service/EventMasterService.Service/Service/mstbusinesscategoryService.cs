using EventMasterService.Application.Interfaces;
using EventMasterService.core.DTOS;
using EventMasterService.Core.DTOS;
using EventMasterService.Service.Interface;
using System;
using System.Collections.Generic;

namespace EventMasterService.Service.Service
{
    public class mstbusinesscategoryService : ImstbusinesscategoryService
    {
        private readonly ImstbusinesscategoryRepository _mstbusinesscategoryRepository;

        public mstbusinesscategoryService(ImstbusinesscategoryRepository loginRepository)
        {
            _mstbusinesscategoryRepository = loginRepository;
        }

        public int Delete(DeleteDTO delentity)
        {
            return _mstbusinesscategoryRepository.Delete(delentity);
        }

        public mstbusinesscategoryDTO GetById(Guid Id)
        {
            return _mstbusinesscategoryRepository.GetById(Id);
        }

        public IEnumerable<mstbusinesscategorylist> GetAllList()
        {
            return _mstbusinesscategoryRepository.GetAllList();
        }

        public int SaveData(mstbusinesscategoryDTO entity)
        {
            return _mstbusinesscategoryRepository.SaveData(entity);
        }

    }
}
