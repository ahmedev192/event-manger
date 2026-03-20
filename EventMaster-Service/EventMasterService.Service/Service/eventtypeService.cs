using EventMasterService.Application.Interfaces;
using EventMasterService.core.DTOS;
using EventMasterService.Core.DTOS;
using EventMasterService.Service.Interface;
using System;
using System.Collections.Generic;

namespace EventMasterService.Service.Service
{
    public class eventtypeService : IeventtypeService
    {
        private readonly IeventtypeRepository _eventtypeRepository;

        public eventtypeService(IeventtypeRepository loginRepository)
        {
            _eventtypeRepository = loginRepository;
        }

        public int Delete(DeleteDTO delentity)
        {
            return _eventtypeRepository.Delete(delentity);
        }

        public eventtypeDTO GetById(Guid Id)
        {
            return _eventtypeRepository.GetById(Id);
        }

        public IEnumerable<eventtypelist> GetAllList()
        {
            return _eventtypeRepository.GetAllList();
        }

        public int SaveData(eventtypeDTO entity)
        {
            return _eventtypeRepository.SaveData(entity);
        }

    }
}
