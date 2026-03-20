using EventMasterService.core.DTOS;
using EventMasterService.core.Entities;
using EventMasterService.Core.DTOS;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EventMasterService.Service.Interface
{
    public interface IstallareaService
    {
        int SaveData(stallareaDTO entity);
        stallareaDTO GetById(Guid Id);
        
        IEnumerable<stallarealist> GetAllList();
        
        int Delete(DeleteDTO delentity);
    }
}
