using EventMasterService.core.DTOS;
using EventMasterService.core.Entities;
using EventMasterService.Core.DTOS;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EventMasterService.Service.Interface
{
    public interface IUserGroupRightsService
    {
        IEnumerable<usergrouprightsDTO> GetById(Guid Id);

        IEnumerable<rightsDTO> GetAllFormsList();

        int SaveData(List<usergrouprightsDTO> entity);

    }
}
