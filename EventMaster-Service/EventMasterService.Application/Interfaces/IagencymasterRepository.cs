using EventMasterService.core.DTOS;
using EventMasterService.Core.DTOS;
using System;
using System.Collections.Generic;
using System.Text;

namespace EventMasterService.Application.Interfaces
{
    public interface IagencymasterRepository
    {
        agencymasterDTO GetById(Guid Id);

        IEnumerable<agencymasterlist> GetAllList();

        int SaveData(agencymasterDTO entity);

        int Delete(DeleteDTO delentity);
    }
}
