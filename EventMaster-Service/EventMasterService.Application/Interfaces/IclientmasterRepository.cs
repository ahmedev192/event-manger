using EventMasterService.core.DTOS;
using EventMasterService.Core.DTOS;
using System;
using System.Collections.Generic;
using System.Text;

namespace EventMasterService.Application.Interfaces
{
    public interface IclientmasterRepository
    {
        clientmasterDTO GetById(Guid Id);

        IEnumerable<clientmasterlist> GetAllList();

        int SaveData(clientmasterDTO entity);

        int Delete(DeleteDTO delentity);
    }
}
