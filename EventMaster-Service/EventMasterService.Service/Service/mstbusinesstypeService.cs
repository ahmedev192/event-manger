using EventMasterService.Application.Interfaces;
using EventMasterService.core.DTOS;
using EventMasterService.Core.DTOS;
using EventMasterService.Service.Interface;
using System;
using System.Collections.Generic;

namespace EventMasterService.Service.Service
{
    public class mstbusinesstypeService : ImstbusinesstypeService
    {
        private readonly ImstbusinesstypeRepository _mstbusinesstypeRepository;

        public mstbusinesstypeService(ImstbusinesstypeRepository loginRepository)
        {
            _mstbusinesstypeRepository = loginRepository;
        }

        public int Delete(DeleteDTO delentity)
        {
            return _mstbusinesstypeRepository.Delete(delentity);
        }

        public mstbusinesstypeDTO GetById(Guid Id)
        {
            return _mstbusinesstypeRepository.GetById(Id);
        }

        public IEnumerable<mstbusinesstypelist> GetAllList()
        {
            return _mstbusinesstypeRepository.GetAllList();
        }

        public int SaveData(mstbusinesstypeDTO entity)
        {
            return _mstbusinesstypeRepository.SaveData(entity);
        }

    }
}
