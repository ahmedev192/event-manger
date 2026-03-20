using EventMasterService.Application.Interfaces;
using EventMasterService.core.DTOS;
using EventMasterService.Core.DTOS;
using EventMasterService.Service.Interface;
using System;
using System.Collections.Generic;

namespace EventMasterService.Service.Service
{
    public class eventcategoryService : IeventcategoryService
    {
        private readonly IeventcategoryRepository _eventcategoryRepository;

        public eventcategoryService(IeventcategoryRepository loginRepository)
        {
            _eventcategoryRepository = loginRepository;
        }

        public int Delete(DeleteDTO delentity)
        {
            return _eventcategoryRepository.Delete(delentity);
        }

        public eventcategoryDTO GetById(Guid Id)
        {
            return _eventcategoryRepository.GetById(Id);
        }

        public IEnumerable<eventcategorylist> GetAllList()
        {
            return _eventcategoryRepository.GetAllList();
        }

        public int SaveData(eventcategoryDTO entity)
        {
            return _eventcategoryRepository.SaveData(entity);
        }

    }
}
