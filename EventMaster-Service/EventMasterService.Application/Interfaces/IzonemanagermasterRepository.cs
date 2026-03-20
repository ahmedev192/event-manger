using EventMasterService.core.DTOS;
using EventMasterService.Core.DTOS;
using System;
using System.Collections.Generic;
using System.Text;

namespace EventMasterService.Application.Interfaces
{
    public interface IzonemanagermasterRepository
    {
        zonemanagermasterDTO GetById(Guid Id);

        IEnumerable<zonemanagermasterlist> GetAllList();

        int SaveData(zonemanagermasterDTO entity);

        int Delete(DeleteDTO delentity);
    }
}
