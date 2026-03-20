using EventMasterService.Application.Interfaces;
using EventMasterService.core.DTOS;
using EventMasterService.Core.DTOS;
using EventMasterService.Service.Interface;
using System;
using System.Collections.Generic;

namespace EventMasterService.Service.Service
{
    public class mstservicetypeService : ImstservicetypeService
    {
        private readonly ImstservicetypeRepository _mstservicetypeRepository;

        public mstservicetypeService(ImstservicetypeRepository loginRepository)
        {
            _mstservicetypeRepository = loginRepository;
        }

        public int Delete(DeleteDTO delentity)
        {
            return _mstservicetypeRepository.Delete(delentity);
        }

        public mstservicetypeDTO GetById(Guid Id)
        {
            return _mstservicetypeRepository.GetById(Id);
        }

        public IEnumerable<mstservicetypelist> GetAllList()
        {
            return _mstservicetypeRepository.GetAllList();
        }

        public int SaveData(mstservicetypeDTO entity)
        {
            return _mstservicetypeRepository.SaveData(entity);
        }

    }
}
