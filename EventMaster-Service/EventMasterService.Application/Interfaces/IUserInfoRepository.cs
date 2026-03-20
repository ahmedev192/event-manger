using EventMasterService.core.DTOS;
using EventMasterService.core.Entities;
using EventMasterService.Core.DTOS;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EventMasterService.Application.Interfaces
{
    public interface IUserInfoRepository
    {
        int SaveData(userinfoDTO entity);

        userinfoDTO GetById(Double Id);

        IEnumerable<userinfoDTO> GetAllList();
        
    }
}
