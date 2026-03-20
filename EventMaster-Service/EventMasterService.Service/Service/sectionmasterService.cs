using EventMasterService.Application.Interfaces;
using EventMasterService.core.DTOS;
using EventMasterService.core.Entities;
using EventMasterService.Core.DTOS;
using EventMasterService.Service.Interface;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EventMasterService.Service.Service
{
    public class sectionmasterService : IsectionmasterService
    {
        private readonly IsectionmasterRepository _role;
        public sectionmasterService(IsectionmasterRepository sectionmasterRepository)
        {
            _role = sectionmasterRepository;
        }
        public int SaveData(sectionmasterDTO entity)
        {
            return _role.SaveData(entity);
        }
        
        public sectionmasterDTO GetById(Guid Id)
        {
            return _role.GetById(Id);
        }
        
        public IEnumerable<sectionmasterlist> GetAllList()
        {
            return _role.GetAllList();
        }
        
        public int Delete(DeleteDTO delentity)
        {
            return _role.Delete(delentity);
        }
    }
}
