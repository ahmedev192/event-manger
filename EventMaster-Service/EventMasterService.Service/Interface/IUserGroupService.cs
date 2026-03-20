using EventMasterService.core.DTOS;
using EventMasterService.core.Entities;
using EventMasterService.Core.DTOS;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EventMasterService.Service.Interface
{
    public interface IUserGroupService
    {
        int SaveData(usergroupmasterDTO entity);
        usergroupmasterDTO GetById(Guid Id);
        
        IEnumerable<usergroupmasterDTO> GetAllList();
        
        int Delete(DeleteDTO delentity);
    }
}
