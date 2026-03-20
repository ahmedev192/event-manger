using EventMasterService.core.DTOS;
using EventMasterService.core.Entities;
using EventMasterService.Core.DTOS;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EventMasterService.Service.Interface
{
    public interface IeventmasterService
    {
        int SaveData(eventmasterDTO entity);

        eventmasterDTO GetById(Guid Id);
        
        eventmasterdtl GetByDetailId(Guid Id);
        
        IEnumerable<eventmasterlist> GetAllList();
        
        int Delete(DeleteDTO delentity);
    }
}
