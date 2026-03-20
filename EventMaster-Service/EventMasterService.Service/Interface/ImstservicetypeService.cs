using EventMasterService.core.DTOS;
using EventMasterService.Core.DTOS;
using System;
using System.Collections.Generic;
using System.Text;

namespace EventMasterService.Service.Interface
{

    public interface ImstservicetypeService
    {

        mstservicetypeDTO GetById(Guid Id);

        IEnumerable<mstservicetypelist> GetAllList();

        int SaveData(mstservicetypeDTO entity);

        int Delete(DeleteDTO delentity);
    }
}
