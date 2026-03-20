using EventMasterService.core.DTOS;
using EventMasterService.core.Entities;
using EventMasterService.Core.DTOS;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EventMasterService.Service.Interface
{
    public interface IUserInfoService
    {
        int SaveData(userinfoDTO entity);
        
        userinfoDTO GetById(Double Id);

        IEnumerable<userinfoDTO> GetAllList();
        
    }
}
