using EventMasterService.core.DTOS;
using EventMasterService.Core.DTOS;
using System;
using System.Collections.Generic;
using System.Text;

namespace EventMasterService.Service.Interface
{
    public interface IinventorymasterService
    {
    
        inventorymasterDTO GetById(Guid Id);

        IEnumerable<inventorymasterlist> GetAllList();

        int SaveData(inventorymasterDTO entity);

        int Delete(DeleteDTO delentity);
    }
}
