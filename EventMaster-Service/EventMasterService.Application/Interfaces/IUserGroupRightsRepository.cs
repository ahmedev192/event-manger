using EventMasterService.core.DTOS;
using EventMasterService.core.Entities;
using EventMasterService.Core.DTOS;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EventMasterService.Application.Interfaces
{
    public interface IUserGroupRightsRepository
    {
        IEnumerable<usergrouprightsDTO> GetById(Guid Id);

        IEnumerable<rightsDTO> GetAllFormsList();

        int SaveData(List<usergrouprightsDTO> entity);

    }
}
