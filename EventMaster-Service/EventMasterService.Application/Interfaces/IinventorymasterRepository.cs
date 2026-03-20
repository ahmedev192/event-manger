using EventMasterService.core.DTOS;
using EventMasterService.Core.DTOS;
using System;
using System.Collections.Generic;
using System.Text;

namespace EventMasterService.Application.Interfaces
{
    public interface IinventorymasterRepository
    {
        inventorymasterDTO GetById(Guid Id);

        IEnumerable<inventorymasterlist> GetAllList();

        int SaveData(inventorymasterDTO entity);

        int Delete(DeleteDTO delentity);
    }
}
