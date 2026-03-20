using EventMasterService.core.DTOS;
using EventMasterService.Core.DTOS;
using System;
using System.Collections.Generic;
using System.Text;

namespace EventMasterService.Service.Interface
{

    public interface ICountryService
    {

        countrymasterDTO GetById(Guid Id);

        IEnumerable<countrymasterlist> GetAllList();

        int SaveData(countrymasterDTO entity);

        int Delete(DeleteDTO delentity);
    }
}
