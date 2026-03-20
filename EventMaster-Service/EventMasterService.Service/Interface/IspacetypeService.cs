using EventMasterService.core.DTOS;
using EventMasterService.core.Entities;
using EventMasterService.Core.DTOS;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EventMasterService.Service.Interface
{
    public interface IspacetypeService
    {
        int SaveData(spacetypeDTO entity);
        spacetypeDTO GetById(Guid Id);
        
        IEnumerable<spacetypelist> GetAllList();
        
        int Delete(DeleteDTO delentity);
    }
}
