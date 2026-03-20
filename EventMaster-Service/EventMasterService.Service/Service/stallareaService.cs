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
    public class stallareaService : IstallareaService
    {
        private readonly IstallareaRepository _role;
        public stallareaService(IstallareaRepository stallareaRepository)
        {
            _role = stallareaRepository;
        }
        public int SaveData(stallareaDTO entity)
        {
            return _role.SaveData(entity);
        }
        
        public stallareaDTO GetById(Guid Id)
        {
            return _role.GetById(Id);
        }
        
        public IEnumerable<stallarealist> GetAllList()
        {
            return _role.GetAllList();
        }
        
        public int Delete(DeleteDTO delentity)
        {
            return _role.Delete(delentity);
        }
    }
}
