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
    public class spacetypeService : IspacetypeService
    {
        private readonly IspacetypeRepository _role;
        public spacetypeService(IspacetypeRepository spacetypeRepository)
        {
            _role = spacetypeRepository;
        }
        public int SaveData(spacetypeDTO entity)
        {
            return _role.SaveData(entity);
        }
        
        public spacetypeDTO GetById(Guid Id)
        {
            return _role.GetById(Id);
        }
        
        public IEnumerable<spacetypelist> GetAllList()
        {
            return _role.GetAllList();
        }
        
        public int Delete(DeleteDTO delentity)
        {
            return _role.Delete(delentity);
        }
    }
}
