using EventMasterService.core.DTOS;
using EventMasterService.core.Entities;
using EventMasterService.Core.DTOS;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EventMasterService.Application.Interfaces
{
    public interface IUserGroupRepository
    {
        int SaveData(usergroupmasterDTO entity);
        
        usergroupmasterDTO GetById(Guid Id);
        
        IEnumerable<usergroupmasterDTO> GetAllList();
        int Delete(DeleteDTO delentity);
    }
}
