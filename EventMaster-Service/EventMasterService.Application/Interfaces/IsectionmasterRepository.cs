using EventMasterService.core.DTOS;
using EventMasterService.core.Entities;
using EventMasterService.Core.DTOS;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EventMasterService.Application.Interfaces
{
    public interface IsectionmasterRepository
    {
        int SaveData(sectionmasterDTO entity);
        
        sectionmasterDTO GetById(Guid Id);
        
        IEnumerable<sectionmasterlist> GetAllList();
        int Delete(DeleteDTO delentity);
    }
}
