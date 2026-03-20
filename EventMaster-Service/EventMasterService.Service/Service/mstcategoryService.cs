using EventMasterService.Application.Interfaces;
using EventMasterService.core.DTOS;
using EventMasterService.Core.DTOS;
using EventMasterService.Service.Interface;
using System;
using System.Collections.Generic;

namespace EventMasterService.Service.Service
{
    public class mstcategoryService : ImstcategoryService
    {
        private readonly ImstcategoryRepository _mstcategoryRepository;

        public mstcategoryService(ImstcategoryRepository loginRepository)
        {
            _mstcategoryRepository = loginRepository;
        }

        public int Delete(DeleteDTO delentity)
        {
            return _mstcategoryRepository.Delete(delentity);
        }

        public mstcategoryDTO GetById(Guid Id)
        {
            return _mstcategoryRepository.GetById(Id);
        }

        public IEnumerable<mstcategorylist> GetAllList()
        {
            return _mstcategoryRepository.GetAllList();
        }

        public int SaveData(mstcategoryDTO entity)
        {
            return _mstcategoryRepository.SaveData(entity);
        }

    }
}
