using EventMasterService.core.DTOS;
using EventMasterService.Core.DTOS;
using System;
using System.Collections.Generic;
using System.Text;

namespace EventMasterService.Application.Interfaces
{
    public interface ICityRepository
    {
        citymasterDTO GetById(Guid Id);

        IEnumerable<citymasterlist> GetAllList();

        int SaveData(citymasterDTO entity);

        int Delete(DeleteDTO delentity);
    }
}
