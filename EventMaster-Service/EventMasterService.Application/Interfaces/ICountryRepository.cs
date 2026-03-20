using EventMasterService.core.DTOS;
using EventMasterService.Core.DTOS;
using System;
using System.Collections.Generic;
using System.Text;

namespace EventMasterService.Application.Interfaces
{
    public interface ICountryRepository
    {
        countrymasterDTO GetById(Guid Id);

        IEnumerable<countrymasterlist> GetAllList();

        int SaveData(countrymasterDTO entity);

        int Delete(DeleteDTO delentity);
    }
}
