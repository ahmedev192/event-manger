using EventMasterService.core.DTOS;
using EventMasterService.Core.DTOS;
using System;
using System.Collections.Generic;
using System.Text;

namespace EventMasterService.Service.Interface
{

    public interface ImstbusinesstypeService
    {

        mstbusinesstypeDTO GetById(Guid Id);

        IEnumerable<mstbusinesstypelist> GetAllList();

        int SaveData(mstbusinesstypeDTO entity);

        int Delete(DeleteDTO delentity);
    }
}
