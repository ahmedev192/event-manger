using EventMasterService.core.DTOS;
using EventMasterService.core.Entities;
using EventMasterService.Core.DTOS;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EventMasterService.Application.Interfaces
{
    public interface IeventmasterRepository
    {
        int SaveData(eventmasterDTO entity);
        
        eventmasterDTO GetById(Guid Id);
        
        eventmasterdtl GetByDetailId(Guid Id);
        
        IEnumerable<eventmasterlist> GetAllList();
        int Delete(DeleteDTO delentity);
    }
}
