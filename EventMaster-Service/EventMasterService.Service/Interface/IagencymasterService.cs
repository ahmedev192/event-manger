using EventMasterService.core.DTOS;
using EventMasterService.Core.DTOS;
using System;
using System.Collections.Generic;
using System.Text;

namespace EventMasterService.Service.Interface
{
    public interface IagencymasterService
    {
    
        agencymasterDTO GetById(Guid Id);

        IEnumerable<agencymasterlist> GetAllList();

        int SaveData(agencymasterDTO entity);

        int Delete(DeleteDTO delentity);
    }
}
