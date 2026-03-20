using EventMasterService.core.DTOS;
using EventMasterService.core.Entities;
using EventMasterService.Core.DTOS;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EventMasterService.Service.Interface
{
    public interface IsectionmasterService
    {
        int SaveData(sectionmasterDTO entity);
        sectionmasterDTO GetById(Guid Id);
        
        IEnumerable<sectionmasterlist> GetAllList();
        
        int Delete(DeleteDTO delentity);
    }
}
